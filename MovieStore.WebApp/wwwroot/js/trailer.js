const CONFIG = {
    width: 640,
    height: 360,
    defaultClipMs: 3000,
    transitionMs: 350,
    letterboxHeight: 34
};

const rand = (min, max) => min + Math.random() * (max - min);

let sharedAudioCtx = null;
let stopCurrentTrailer = null;

function getAudioContext() {
    sharedAudioCtx ??= new AudioContext();
    return sharedAudioCtx;
}

function buildAssetUrl(folder, fileName) {
    return `/assets/${folder}/${encodeURIComponent(fileName)}`;
}

function readTrailerConfig(dataScript) {
    const raw = JSON.parse(dataScript.textContent);
    return {
        clips: (raw.clips ?? []).map(c => ({
            name: c.name,
            transition: c.transition ?? 'cut',
            startScale: Number(c.startScale ?? rand(1.0, 1.12)),
            endScale: Number(c.endScale ?? rand(1.14, 1.32))
        })),
        colorCorrection: raw.colorCorrection ?? 'none',
        music: raw.music ?? '',
        sounds: (raw.sounds ?? []).map(s => ({
            name: s.name,
            startedAt: Number(s.startedAt ?? 0)
        }))
    };
}

async function fetchVideoBlob(url) {
    const res = await fetch(url);
    if (!res.ok) throw new Error(`HTTP ${res.status}: ${url}`);
    return res.blob();
}

function createVideoFromBlob(blob, url) {
    const objectUrl = URL.createObjectURL(blob);

    return new Promise((resolve, reject) => {
        const video = document.createElement('video');
        video.muted = true;
        video.playsInline = true;
        video.loop = true;
        video.preload = 'auto';

        video.onloadeddata = () => resolve({ video, objectUrl });
        video.onerror = () => {
            const code = video.error?.code;
            URL.revokeObjectURL(objectUrl);
            reject(new Error(`Ошибка декодирования (code=${code}): ${url}`));
        };

        video.src = objectUrl;
        video.load();
    });
}

function releaseVideo({ video, objectUrl }) {
    video.pause();
    video.removeAttribute('src');
    video.load();
    URL.revokeObjectURL(objectUrl);
}

async function loadAudioBuffer(audioCtx, url) {
    try {
        const res = await fetch(url);
        if (!res.ok) return null;
        const arrayBuffer = await res.arrayBuffer();
        return await audioCtx.decodeAudioData(arrayBuffer);
    } catch {
        return null;
    }
}

async function loadTrailerMedia(audioCtx, trailer) {
    const [clipBlobs, musicBuffer, sfxBuffers] = await Promise.all([
        Promise.all(trailer.clips.map(async clip => {
            const url = buildAssetUrl('clips', clip.name);
            const blob = await fetchVideoBlob(url);
            return { ...clip, url, blob };
        })),
        trailer.music ? loadAudioBuffer(audioCtx, buildAssetUrl('music', trailer.music)) : null,
        Promise.all(trailer.sounds.map(async sound => ({
            startedAt: sound.startedAt,
            buffer: await loadAudioBuffer(audioCtx, buildAssetUrl('sfx', sound.name))
        })))
    ]);

    return { clipBlobs, musicBuffer, sfxBuffers };
}

function scheduleAudio(audioCtx, { musicBuffer, sfxBuffers }, totalDurationSec) {
    const startTime = audioCtx.currentTime;
    const endTime = startTime + totalDurationSec;
    const sources = [];

    if (musicBuffer) {
        const source = audioCtx.createBufferSource();
        source.buffer = musicBuffer;

        const gain = audioCtx.createGain();
        gain.gain.setValueAtTime(0.45, startTime);
        gain.gain.setValueAtTime(0.45, Math.max(startTime, endTime - 0.8));
        gain.gain.linearRampToValueAtTime(0, endTime);

        source.connect(gain).connect(audioCtx.destination);
        source.start(startTime);
        source.stop(endTime);
        sources.push(source);
    }

    for (const sfx of sfxBuffers) {
        if (!sfx.buffer || sfx.startedAt >= totalDurationSec) continue;

        const source = audioCtx.createBufferSource();
        source.buffer = sfx.buffer;
        source.connect(audioCtx.destination);
        source.start(startTime + Math.max(0, sfx.startedAt));
        source.stop(endTime);
        sources.push(source);
    }

    return sources;
}

function getTransitionEffect(type, intensity) {
    if (type === 'black') return { color: '0,0,0', alpha: intensity, blur: 0 };
    if (type === 'white') return { color: '255,255,255', alpha: intensity, blur: 0 };
    if (type === 'blur') return { color: null, alpha: 0, blur: intensity * 10 };
    return null;
}

function drawCinemaOverlay(ctx) {
    ctx.save();
    ctx.filter = 'none';

    const grad = ctx.createRadialGradient(
        CONFIG.width / 2, CONFIG.height / 2, CONFIG.height * 0.3,
        CONFIG.width / 2, CONFIG.height / 2, CONFIG.width * 0.65
    );
    grad.addColorStop(0, 'rgba(0, 0, 0, 0)');
    grad.addColorStop(1, 'rgba(0, 0, 0, 0.55)');
    ctx.fillStyle = grad;
    ctx.fillRect(0, 0, CONFIG.width, CONFIG.height);

    ctx.fillStyle = '#000';
    ctx.fillRect(0, 0, CONFIG.width, CONFIG.letterboxHeight);
    ctx.fillRect(0, CONFIG.height - CONFIG.letterboxHeight, CONFIG.width, CONFIG.letterboxHeight);

    ctx.restore();
}

function initStudio(root) {
    const canvas = root.querySelector('[data-canvas]');
    const ctx = canvas.getContext('2d');
    const btnPlay = root.querySelector('[data-btn-play]');
    const statusEl = root.querySelector('[data-status]');
    const jsonScript = root.querySelector('[data-trailer-json]');

    const trailer = readTrailerConfig(jsonScript);

    if (!trailer.clips.length) {
        statusEl.textContent = 'Список клипов пуст.';
        return;
    }

    ctx.fillStyle = '#0a0a0c';
    ctx.fillRect(0, 0, CONFIG.width, CONFIG.height);
    drawCinemaOverlay(ctx);
    statusEl.textContent = 'Нажмите Play для просмотра.';
    btnPlay.disabled = false;

    let cachedMedia = null;

    btnPlay.addEventListener('click', async () => {
        if (stopCurrentTrailer) {
            stopCurrentTrailer(true);
        }

        btnPlay.disabled = true;
        statusEl.textContent = 'Загрузка медиафайлов…';

        let rafId = null;
        let activeVideos = [];
        let activeAudioNodes = [];
        let cancelled = false;

        const stop = (resetStatus = false) => {
            cancelled = true;
            if (rafId !== null) cancelAnimationFrame(rafId);

            for (const source of activeAudioNodes) {
                try {
                    source.stop();
                } catch {
                    // Нода уже могла завершиться естественным образом
                }
            }

            activeAudioNodes = [];
            activeVideos.forEach(releaseVideo);
            activeVideos = [];
            btnPlay.disabled = false;

            if (resetStatus) {
                statusEl.textContent = 'Нажмите Play для просмотра.';
            }

            if (stopCurrentTrailer === stop) {
                stopCurrentTrailer = null;
            }
        };

        const handleError = (err) => {
            stop();
            console.error(err);
            statusEl.textContent = `Ошибка: ${err.message}`;
        };

        stopCurrentTrailer = stop;

        try {
            const audioCtx = getAudioContext();
            if (audioCtx.state === 'suspended') {
                await audioCtx.resume();
            }

            cachedMedia ??= await loadTrailerMedia(audioCtx, trailer);
            if (cancelled) return;

            activeVideos = await Promise.all(
                cachedMedia.clipBlobs.map(async clip => {
                    const media = await createVideoFromBlob(clip.blob, clip.url);
                    return { ...clip, ...media };
                })
            );
            if (cancelled) {
                stop();
                return;
            }

            statusEl.textContent = 'Воспроизведение трейлера…';

            const totalDurationSec = (activeVideos.length * CONFIG.defaultClipMs) / 1000;
            activeAudioNodes = scheduleAudio(audioCtx, cachedMedia, totalDurationSec);

            let currentIdx = 0;
            let prevTransition = 'cut';

            const playClip = async () => {
                if (cancelled) return;

                if (currentIdx >= activeVideos.length) {
                    stop();
                    statusEl.textContent = 'Готово. Можно посмотреть ещё раз.';
                    return;
                }

                const clip = activeVideos[currentIdx];
                const { video } = clip;
                video.currentTime = 0;
                await video.play();

                const clipStartTime = performance.now();

                const render = (now) => {
                    if (cancelled) return;

                    const elapsed = now - clipStartTime;
                    const progress = Math.min(elapsed / CONFIG.defaultClipMs, 1);
                    const remaining = CONFIG.defaultClipMs - elapsed;

                    const scale = clip.startScale + (clip.endScale - clip.startScale) * progress;
                    const drawW = CONFIG.width * scale;
                    const drawH = CONFIG.height * scale;
                    const drawX = (CONFIG.width - drawW) / 2;
                    const drawY = (CONFIG.height - drawH) / 2;

                    let effect = null;
                    if (currentIdx > 0 && elapsed < CONFIG.transitionMs) {
                        effect = getTransitionEffect(prevTransition, 1 - elapsed / CONFIG.transitionMs);
                    } else if (currentIdx < activeVideos.length - 1 && remaining < CONFIG.transitionMs) {
                        effect = getTransitionEffect(clip.transition, 1 - remaining / CONFIG.transitionMs);
                    }

                    ctx.save();
                    ctx.clearRect(0, 0, CONFIG.width, CONFIG.height);

                    const filters = [];
                    if (trailer.colorCorrection !== 'none') filters.push(trailer.colorCorrection);
                    if (effect?.blur > 0) filters.push(`blur(${effect.blur.toFixed(1)}px)`);
                    ctx.filter = filters.length ? filters.join(' ') : 'none';

                    ctx.drawImage(video, drawX, drawY, drawW, drawH);

                    if (effect?.color && effect.alpha > 0) {
                        ctx.filter = 'none';
                        ctx.fillStyle = `rgba(${effect.color}, ${effect.alpha})`;
                        ctx.fillRect(0, 0, CONFIG.width, CONFIG.height);
                    }

                    ctx.restore();
                    drawCinemaOverlay(ctx);

                    if (progress < 1) {
                        rafId = requestAnimationFrame(render);
                    } else {
                        video.pause();
                        prevTransition = clip.transition;
                        currentIdx++;
                        playClip().catch(handleError);
                    }
                };

                rafId = requestAnimationFrame(render);
            };

            playClip().catch(handleError);
        } catch (err) {
            handleError(err);
        }
    });
}

document.querySelectorAll('[data-trailer-studio]').forEach(initStudio);