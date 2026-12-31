const DEFAULT_CLIP_MS = 3000;
const TRANSITION_MS = 350;
const TITLE_OVERLAY_MS = 1500;

let audioCtx = null;
let currentRunId = 0;
let animationId = null;
let resolveCurrentClip = null;
let activeVideos = [];
let activeAudioNodes = [];
let activeBlock = null;

export function initBlock(root) {
    let block = createBlock(root);
    drawPoster(block, null);
    block.playButton.disabled = false;
    block.playButton.addEventListener("click", () => {
        playTrailer(block);
    });
    loadPreview(block);
}

function createBlock(root) {
    let canvas = root.querySelector("canvas");
    let jsonScript = root.querySelector('script[type="application/json"]');
    let titleInput = root.querySelector("input");
    return {
        canvas: canvas,
        ctx: canvas.getContext("2d"),
        playButton: root.querySelector("button"),
        title: titleInput.value.trim(),
        trailer: JSON.parse(jsonScript.textContent),
        cachedMedia: null,
        firstClipPromise: null,
        posterData: null,
    };
}

async function loadPreview(block) {
    block.firstClipPromise = loadClipBlob(block.trailer.clips[0]);
    let firstClip = await block.firstClipPromise;
    let media = await createVideoFromBlob(firstClip.blob, firstClip.url);
    try {
        drawPoster(block, media.video);
        block.posterData = block.ctx.getImageData(0, 0, block.canvas.width, block.canvas.height);
    }
    finally {
        releaseVideos([media]);
    }
}

function drawPoster(block, sourceVideo) {
    let ctx = block.ctx;
    let width = block.canvas.width;
    let height = block.canvas.height;
    if (sourceVideo) {
        ctx.filter = block.trailer.colorCorrection || "none";
        ctx.drawImage(sourceVideo, 0, 0, width, height);
        ctx.filter = "none";
        ctx.fillStyle = "rgba(0, 0, 0, 0.25)";
        ctx.fillRect(0, 0, width, height);
    }
    else {
        ctx.fillStyle = "#000";
        ctx.fillRect(0, 0, width, height);
    }
    drawTitleText(ctx, block.title, width, height, 1, 1, block.trailer.font);
}

function showPoster(block) {
    if (block.posterData) {
        block.ctx.putImageData(block.posterData, 0, 0);
        return;
    }
    drawPoster(block, null);
}

async function playTrailer(block) {
    stopTrailer();
    let runId = currentRunId;
    activeBlock = block;
    block.playButton.disabled = true;
    try {
        await resumeAudioContext();
        if (runId != currentRunId) {
            return;
        }
        if (!block.cachedMedia) {
            block.cachedMedia = await loadTrailerMedia(block);
        }
        if (runId != currentRunId) {
            return;
        }
        await startTrailer(block, runId);
        if (runId == currentRunId) {
            stopTrailer();
        }
    }
    catch (err) {
        if (runId == currentRunId) {
            stopTrailer();
        }
        console.error(err);
    }
}

async function resumeAudioContext() {
    if (!audioCtx) {
        audioCtx = new AudioContext();
    }
    if (audioCtx.state == "suspended") {
        await audioCtx.resume();
    }
}

async function startTrailer(block, runId) {
    let videos = await createVideos(block.cachedMedia.clipBlobs);
    if (runId != currentRunId) {
        releaseVideos(videos);
        return;
    }
    activeVideos = videos;
    let totalDurationSec = (activeVideos.length * DEFAULT_CLIP_MS) / 1000;
    activeAudioNodes = startAudio(block.cachedMedia, totalDurationSec);
    await playAllClips(block, activeVideos, runId);
}

function stopTrailer() {
    currentRunId++;
    cancelCurrentAnimation();
    stopAudio();
    releaseVideos(activeVideos);
    activeVideos = [];
    resetActiveBlock();
}

function cancelCurrentAnimation() {
    if (animationId != null) {
        cancelAnimationFrame(animationId);
        animationId = null;
    }
    if (resolveCurrentClip) {
        resolveCurrentClip();
        resolveCurrentClip = null;
    }
}

function stopAudio() {
    for (let source of activeAudioNodes) {
        source.stop();
    }
    activeAudioNodes = [];
}

function resetActiveBlock() {
    if (!activeBlock) {
        return;
    }
    let block = activeBlock;
    activeBlock = null;
    block.playButton.disabled = false;
    block.ctx.clearRect(0, 0, block.canvas.width, block.canvas.height);
    showPoster(block);
}

function buildAssetUrl(folder, fileName) {
    return `/assets/${folder}/${encodeURIComponent(fileName)}`;
}

async function loadTrailerMedia(block) {
    let trailer = block.trailer;
    let clipPromises = createClipPromises(block);
    let musicUrl = buildAssetUrl("music", trailer.music);
    let musicPromise = loadAudioBuffer(musicUrl);
    let sfxPromises = [];
    for (let sound of trailer.sounds) {
        sfxPromises.push(loadSfx(sound));
    }
    let results = await Promise.all([
        Promise.all(clipPromises),
        musicPromise,
        Promise.all(sfxPromises)
    ]);
    return {
        clipBlobs: results[0],
        musicBuffer: results[1],
        sfxBuffers: results[2]
    };
}

function createClipPromises(block) {
    let clips = block.trailer.clips;
    let clipPromises = [];
    for (let i = 0; i < clips.length; i++) {
        if (i == 0 && block.firstClipPromise) {
            clipPromises.push(block.firstClipPromise);
        }
        else {
            clipPromises.push(loadClipBlob(clips[i]));
        }
    }
    return clipPromises;
}

async function loadClipBlob(clip) {
    let url = buildAssetUrl("clips", clip.name);
    let response = await fetch(url);
    if (!response.ok) {
        throw new Error(`HTTP ${response.status}: ${url}`);
    }
    let blob = await response.blob();
    return {
        name: clip.name,
        transition: clip.transition,
        url: url,
        blob: blob
    };
}

async function loadSfx(sound) {
    let url = buildAssetUrl("sfx", sound.name);
    let buffer = await loadAudioBuffer(url);
    return {
        startedAt: sound.startedAt,
        buffer: buffer
    };
}

async function loadAudioBuffer(url) {
    try {
        let response = await fetch(url);
        if (!response.ok) {
            return null;
        }
        let arrayBuffer = await response.arrayBuffer();
        return await audioCtx.decodeAudioData(arrayBuffer);
    }
    catch {
        return null;
    }
}

async function createVideos(clipBlobs) {
    let promises = [];
    for (let clip of clipBlobs) {
        promises.push(createSingleVideo(clip));
    }
    return await Promise.all(promises);
}

async function createSingleVideo(clip) {
    let media = await createVideoFromBlob(clip.blob, clip.url);
    return {
        name: clip.name,
        transition: clip.transition,
        video: media.video,
        objectUrl: media.objectUrl
    };
}

function createVideoFromBlob(blob, url) {
    let objectUrl = URL.createObjectURL(blob);
    return new Promise((resolve, reject) => {
        let video = document.createElement("video");
        video.muted = true;
        video.playsInline = true;
        video.loop = true;
        video.preload = "auto";
        video.onloadeddata = () => {
            resolve({ video: video, objectUrl: objectUrl });
        };
        video.onerror = () => {
            let code = video.error.code;
            URL.revokeObjectURL(objectUrl);
            reject(new Error(`(code=${code}): ${url}`));
        };
        video.src = objectUrl;
        video.load();
    });
}

function releaseVideos(videos) {
    for (let item of videos) {
        item.video.pause();
        item.video.removeAttribute("src");
        item.video.load();
        URL.revokeObjectURL(item.objectUrl);
    }
}

function startAudio(media, totalDurationSec) {
    let startTime = audioCtx.currentTime;
    let endTime = startTime + totalDurationSec;
    let sources = [];
    sources.push(createAudioSource(media.musicBuffer, startTime, endTime));
    for (let sfx of media.sfxBuffers) {
        if (!sfx.buffer || sfx.startedAt >= totalDurationSec) {
            continue;
        }
        sources.push(createAudioSource(sfx.buffer, startTime + sfx.startedAt, endTime));
    }
    return sources;
}

function createAudioSource(buffer, startTime, endTime) {
    let source = audioCtx.createBufferSource();
    source.buffer = buffer;
    source.connect(audioCtx.destination);
    source.start(startTime);
    source.stop(endTime);
    return source;
}

async function playAllClips(block, videos, runId) {
    for (let i = 0; i < videos.length; i++) {
        if (runId != currentRunId) {
            return;
        }
        await playSingleClip(block, videos, i, runId);
    }
}

async function playSingleClip(block, videos, index, runId) {
    let video = videos[index].video;
    let clipStartMs = index * DEFAULT_CLIP_MS;
    video.currentTime = 0;
    await video.play();
    if (runId != currentRunId) {
        return;
    }
    return new Promise((resolve) => {
        resolveCurrentClip = resolve;
        let startTime = performance.now();
        const render = (now) => {
            let elapsed = now - startTime;
            let totalElapsed = clipStartMs + elapsed;
            let transition = mapTransition(videos, index, elapsed);
            drawFrame(block.ctx, video, block.trailer.colorCorrection, transition, block.title, totalElapsed, block.trailer.font);
            if (elapsed < DEFAULT_CLIP_MS) {
                animationId = requestAnimationFrame(render);
            }
            else {
                video.pause();
                resolveCurrentClip = null;
                resolve();
            }
        };
        animationId = requestAnimationFrame(render);
    });
}

function mapTransition(videos, index, elapsed) {
    let remaining = DEFAULT_CLIP_MS - elapsed;
    if (index > 0 && elapsed < TRANSITION_MS) {
        return createTransition(videos[index - 1].transition, elapsed);
    }
    if (index < videos.length - 1 && remaining < TRANSITION_MS) {
        return createTransition(videos[index].transition, remaining);
    }
    return null;
}

function createTransition(type, elapsedInWindow) {
    if (type && type != "cut") {
        return { type: type, intensity: 1 - elapsedInWindow / TRANSITION_MS };
    }
    return null;
}

function drawFrame(ctx, video, colorCorrection, transition, title, totalElapsed, font) {
    let width = ctx.canvas.width;
    let height = ctx.canvas.height;
    ctx.save();
    ctx.clearRect(0, 0, width, height);
    setInTransition(ctx, transition, colorCorrection);
    ctx.drawImage(video, 0, 0, width, height);
    setOutTransition(ctx, transition, width, height);
    drawTitleOverlay(ctx, title, totalElapsed, width, height, font);
    ctx.restore();
}

function setInTransition(ctx, transition, colorCorrection) {
    let filter = colorCorrection || "none";
    if (transition && transition.type == "blur") {
        let blur = `blur(${(transition.intensity * 10).toFixed(1)}px)`;
        filter = colorCorrection ? `${colorCorrection} ${blur}` : blur;
    }
    ctx.filter = filter;
}

function setOutTransition(ctx, transition, width, height) {
    if (transition && (transition.type == "black" || transition.type == "white")) {
        let color = transition.type == "black" ? "0, 0, 0" : "255, 255, 255";
        ctx.filter = "none";
        ctx.fillStyle = `rgba(${color}, ${transition.intensity})`;
        ctx.fillRect(0, 0, width, height);
    }
}

function drawTitleOverlay(ctx, title, totalElapsed, width, height, font) {
    let progress = Math.max(0, Math.min(1, totalElapsed / TITLE_OVERLAY_MS));
    let eased = 1 - Math.pow(1 - progress, 2);
    let alpha = getTitleAlpha(progress);
    let scale = 0.85 + 0.35 * eased;
    drawTitleText(ctx, title, width, height, scale, alpha, font);
}

function getTitleAlpha(progress) {
    if (progress < 0.15) {
        return progress / 0.15;
    }
    if (progress > 0.75) {
        return 1 - (progress - 0.75) / 0.25;
    }
    return 1;
}

function drawTitleText(ctx, text, width, height, scale, alpha, font) {
    ctx.save();
    ctx.filter = "none";
    ctx.globalAlpha = Math.max(0, Math.min(1, alpha));
    let baseFontSize = Math.round(height * 0.14);
    ctx.font = `700 ${baseFontSize}px "${font}", sans-serif`;
    ctx.textAlign = "center";
    ctx.textBaseline = "middle";
    let measured = ctx.measureText(text).width;
    let fitScale = Math.min(1, (width * 0.72) / measured);
    ctx.translate(width / 2, height / 2);
    ctx.scale(fitScale * scale, fitScale * scale);
    ctx.shadowColor = "rgba(0, 0, 0, 0.75)";
    ctx.shadowBlur = baseFontSize * 0.25;
    ctx.lineWidth = baseFontSize * 0.08;
    ctx.strokeStyle = "rgba(0, 0, 0, 0.65)";
    ctx.strokeText(text, 0, 0);
    ctx.fillStyle = "#ffffff";
    ctx.fillText(text, 0, 0);
    ctx.restore();
}