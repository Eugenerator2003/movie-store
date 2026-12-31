const DEFAULT_CLIP_MS = 3000;
const TRANSITION_MS = 350;

let audioCtx = null;
let currentRunId = 0;
let animationId = null;
let resolveCurrentClip = null;
let activeVideos = [];
let activeAudioNodes = [];
let activeButton = null;

export function initBlock(root) {
    let canvas = root.querySelector("canvas");
    let jsonScript = root.querySelector('script[type="application/json"]');
    let block = {
        ctx: canvas.getContext("2d"),
        playButton: root.querySelector("button"),
        trailer: JSON.parse(jsonScript.textContent),
        cachedMedia: null
    };

    block.playButton.disabled = false;
    block.playButton.addEventListener("click", () => {
        playTrailer(block);
    });
}

async function playTrailer(block) {
    stopTrailer();
    let runId = currentRunId;

    activeButton = block.playButton;
    activeButton.disabled = true;

    try {
        if (!audioCtx) {
            audioCtx = new AudioContext();
        }
        if (audioCtx.state == "suspended") {
            await audioCtx.resume();
        }
        if (runId != currentRunId) {
            return;
        }

        if (!block.cachedMedia) {
            block.cachedMedia = await loadTrailerMedia(block.trailer);
        }
        if (runId != currentRunId) {
            return;
        }

        await startTrailer(block, runId);

        if (runId == currentRunId) {
            stopTrailer();
        }
    } catch (err) {
        if (runId == currentRunId) {
            stopTrailer();
        }
        console.error(err);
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
    await playAllClips(block.ctx, activeVideos, block.trailer.colorCorrection, runId);
}

function stopTrailer() {
    currentRunId++;

    if (animationId != null) {
        cancelAnimationFrame(animationId);
        animationId = null;
    }

    if (resolveCurrentClip) {
        resolveCurrentClip();
        resolveCurrentClip = null;
    }

    for (let source of activeAudioNodes) {
        source.stop();
    }
    activeAudioNodes = [];

    releaseVideos(activeVideos);
    activeVideos = [];

    if (activeButton) {
        activeButton.disabled = false;
        activeButton = null;
    }
}

function buildAssetUrl(folder, fileName) {
    return `/assets/${folder}/${encodeURIComponent(fileName)}`;
}

async function loadTrailerMedia(trailer) {
    let clipPromises = [];
    for (let clip of trailer.clips) {
        clipPromises.push(loadClipBlob(clip));
    }

    let musicPromise = Promise.resolve(null);
    if (trailer.music) {
        let musicUrl = buildAssetUrl("music", trailer.music);
        musicPromise = loadAudioBuffer(musicUrl);
    }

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
    } catch {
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
            let code = video.error ? video.error.code : undefined;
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

    if (media.musicBuffer) {
        let source = audioCtx.createBufferSource();
        source.buffer = media.musicBuffer;
        updateSource(source, audioCtx.destination, startTime, endTime);
        sources.push(source);
    }

    for (let sfx of media.sfxBuffers) {
        if (!sfx.buffer || sfx.startedAt >= totalDurationSec) {
            continue;
        }

        let offset = Math.max(0, sfx.startedAt);
        let source = audioCtx.createBufferSource();
        source.buffer = sfx.buffer;
        updateSource(source, audioCtx.destination, startTime + offset, endTime);
        sources.push(source);
    }

    return sources;
}

function updateSource(source, destination, startTime, endTime) {
    source.connect(destination);
    source.start(startTime);
    source.stop(endTime);
}

async function playAllClips(ctx, videos, colorCorrection, runId) {
    for (let i = 0; i < videos.length; i++) {
        if (runId != currentRunId) {
            return;
        }
        await playSingleClip(ctx, videos, i, colorCorrection, runId);
    }
}

async function playSingleClip(ctx, videos, index, colorCorrection, runId) {
    let clip = videos[index];
    let video = clip.video;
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
            let transition = mapTransition(videos, index, elapsed);
            drawFrame(ctx, video, colorCorrection, transition);

            if (elapsed < DEFAULT_CLIP_MS) {
                animationId = requestAnimationFrame(render);
            } else {
                video.pause();
                resolveCurrentClip = null;
                resolve();
            }
        }
        animationId = requestAnimationFrame(render);
    });
}

function mapTransition(videos, index, elapsed) {
    let remaining = DEFAULT_CLIP_MS - elapsed;
    if (index > 0 && elapsed < TRANSITION_MS) {
        let type = videos[index - 1].transition;
        if (type && type != "cut") {
            return { type: type, intensity: 1 - elapsed / TRANSITION_MS };
        }
    }
    if (index < videos.length - 1 && remaining < TRANSITION_MS) {
        let type = videos[index].transition;
        if (type && type != "cut") {
            return { type: type, intensity: 1 - remaining / TRANSITION_MS };
        }
    }
    return null;
}

function drawFrame(ctx, video, colorCorrection, transition) {
    let width = ctx.canvas.width;
    let height = ctx.canvas.height;
    ctx.save();
    ctx.clearRect(0, 0, width, height);
    setInTransition(ctx, transition, colorCorrection);
    ctx.drawImage(video, 0, 0, width, height);
    setOutTransition(ctx, transition, width, height);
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