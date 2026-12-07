# Trailer mode: the short videos and the store video (growth plan F6)

Everything comes from the game itself: a bot plays real levels in the Editor, the Unity Recorder writes the takes, and
ffmpeg cuts them into the finished videos with the game's own music and font. There is no AI, no paid tool and no upload:
the user reviews the videos and posts them.

## 1. Record the takes

```
Tools/video/record-takes.sh [/c/temp/gigabolt-videos/takes] [take,take,...]
```

- Runs `Claybreak.Tests.TrailerTakes` (`Assets/Claybreak/Tests/PlayMode/TrailerTakes.cs`) with the Unity Editor **with a
  window**, on a desktop of its own (`Tools/hidden.sh`). The Recorder waits for the end of each frame, which batchmode
  never reaches. The Unity Editor must be closed on this project.
- Each take is a real level from the PLAY button to the result card (and the chest). It plays from a mid-game save
  (earlier worlds cleared, upgrades bought), with notices already seen. The bot:
  - takes the gate that leaves the bigger army, or the smaller one for a failure take;
  - in the assault, aims at the lane with the best gate and holds to launch;
  - taps the notice cards closed.
- Output for each take: `<take>.mp4` (1080x1920, 60 fps, H.264, the game's sound effects, the music off) and `<take>.json`.
  The JSON holds the moments in seconds of the take (gates, assault, win or defeat, giant pose and blow, chest) and the
  army every 0.1 s.
- Limits: a take stops at 110 s of game or 900 s of real time, and the test fails. The script also stops after `LIMIT`
  seconds (default 3600). If Unity stays open after the results are written, stop it by its PID.
- Which takes exist: `TrailerTakes.Takes`. Each take sets the world and level, best or worst gates, the look, whether the
  chest is one win away, and `assist`.
- `assist`: in the boss takes, each real hit on the machine counts this many times. A 15-30 s video cannot show the
  retries and power-ups a player spends on a boss. The value is 1 (the game as it is) except W2-L10 = 3, W3-L8 = 2,
  W4-L10 = 10. It is written in the take's JSON.
- The Unity Recorder (`com.unity.recorder`) is only an Editor tool. It does not go into the game build.

## 2. Cut the videos

```
python -X utf8 Tools/video/make_videos.py [takes] [out=/c/temp/gigabolt-videos] [--only 01,05] --ffmpeg <ffmpeg.exe>
```

- The batch is `Tools/video/lote01.py`. For each video it lists the cuts (take, from and to as moments of the take,
  speed, freeze), the on-screen text (the hook in the first 2 s), the music and the post text.
- The anchors are written as `gate:N`, `assault`, `won`, `giant-pose`, `giant-blow`, `chest-open`, `look#N`,
  `army>=300`, `end`, each with an offset such as `+1.5` or `-0.4`. A new recording keeps the same cuts.
- Output (outside the repository):
  - `NN-name.mp4`: 9:16, 1080x1920, 30 fps, H.264 + AAC, 15-30 s.
  - `NN-name.txt`: title, caption, description and hashtags, with the same base name, so it is easy to import (youtubeGen,
    later).
  - `loja-30s.mp4`: 16:9, 1920x1080, 30 s. It is the store page video: the portrait game in the middle of a blurred copy.
  - `frames/`: two sample frames of each video.
- Every video closes on a 3 s card: the icon and "Gigabolt: Robot Army Run — free on Google Play".
- ffmpeg: any local build with libx264 (e.g. the `ffmpeg-static` npm package), passed with `--ffmpeg` or `$FFMPEG`.
