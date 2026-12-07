"""Growth plan F6 (docs/store/crescimento-organico.md section 4): the short videos and the store video, cut from the takes the
trailer mode recorded (Claybreak.Tests.TrailerTakes, Tools/video/record-takes.sh). Nothing outside the game: the frames and
the sound effects are the takes', the music is the game's own (Assets/Claybreak/Content/Audio, made by Tools/audio), the
text uses the game's font (Baloo 2 ExtraBold) on the studio's ink plate, like the captioned store screenshots (F4). No AI,
no paid tool: ffmpeg (local) and Pillow.

Each video is a list of cuts from the takes, placed by the moments written next to each take (<take>.json: gates with the
army before and after, the assault, the win, the giant's pose and blow, the result, the chest), so a new recording keeps
the same cuts. Then the on-screen text, the hook in the first 2 seconds, the closing card with the call to action, the
world's music under it all and the takes' sound effects over it.

Output, outside the repository (the user reviews and posts; nothing here uploads anything):
  <out>/NN-<name>.mp4   9:16 1080x1920, 30 fps, H.264 + AAC, 15-30 s (Shorts, TikTok, Reels)
  <out>/NN-<name>.txt   post title, caption, description and suggested hashtags (same base name: easy to import)
  <out>/loja-30s.mp4 + .txt   the store page video, 16:9 1920x1080, 30 s
  <out>/frames/         sample frames of each video

Usage: python -X utf8 Tools/video/make_videos.py [takes=C:/temp/gigabolt-videos/takes] [out=C:/temp/gigabolt-videos]
                                                [--only NN,...] [--ffmpeg <path>]
ffmpeg: the --ffmpeg path, else $FFMPEG, else ffmpeg on the PATH.
"""
import json
import os
import pathlib
import shutil
import subprocess
import sys
import tempfile

from PIL import Image, ImageDraw, ImageFilter, ImageFont

sys.path.insert(0, str(pathlib.Path(__file__).resolve().parent))
import lote01  # noqa: E402  (the batch: which cuts, which text, which captions)

ROOT = pathlib.Path(__file__).resolve().parents[2]
FONT = ROOT / "Assets" / "Claybreak" / "Content" / "Fonts" / "Baloo2-ExtraBold.ttf"
AUDIO = ROOT / "Assets" / "Claybreak" / "Content" / "Audio"
ICON = ROOT / "docs" / "store" / "graficos" / "icone-512.png"

INK = (0x3B, 0x2F, 0x4A)      # UiRoleColors.Ink (studio standard)
REWARD = (0xFF, 0xCF, 0x3A)   # UiRoleColors.Reward, the highlighted word
WHITE = (255, 255, 255)
W, H, FPS = 1080, 1920, 30
MARGIN = 60
PLATE_HEIGHT = 230
MUSIC_VOLUME = 0.55
SFX_VOLUME = 1.0
CTA_SECONDS = 3.0
TITLE = "Gigabolt: Robot Army Run"
CTA = "free on Google Play"


# ---------------------------------------------------------------- takes and moments

class TakeInfo:
    def __init__(self, folder, name):
        self.name = name
        self.movie = folder / f"{name}.mp4"
        data = json.loads((folder / f"{name}.json").read_text(encoding="utf-8"))
        self.data = data
        self.moments = data["moments"]
        self.duration = data["duration"]
        if not self.movie.exists():
            raise SystemExit(f"take {name}: {self.movie} is missing")

    def at(self, anchor):
        """Seconds of the take for an anchor: a number, 'kind', 'kind#n' (n-th, from 0; -1 the last), 'gate:n' (gate index),
        'army>=N' (first army sample of at least N units), each with an optional '+s' or '-s' offset."""
        if isinstance(anchor, (int, float)):
            return float(anchor)
        offset = 0.0
        for sign in ("+", "-"):
            head, sep, tail = anchor.rpartition(sign)
            if sep and head and _is_number(tail):
                anchor, offset = head, float(tail) * (1 if sign == "+" else -1)
                break
        if anchor == "end":
            return self.duration + offset
        if anchor.startswith("gate:"):
            index = int(anchor[5:])
            gates = [m for m in self.moments if m["kind"] == "gate"]
            return gates[index]["t"] + offset
        if anchor.startswith("army>="):
            need = int(anchor[6:])
            for t, units in self.data.get("army", []):
                if units >= need:
                    return t + offset
            raise SystemExit(f"take {self.name}: the army never reaches {need}")
        kind, _, nth = anchor.partition("#")
        found = [m for m in self.moments if m["kind"] == kind]
        if not found:
            raise SystemExit(f"take {self.name}: no moment '{kind}' (has {sorted({m['kind'] for m in self.moments})})")
        return found[int(nth) if nth else 0]["t"] + offset


def _is_number(text):
    try:
        float(text)
        return True
    except ValueError:
        return False


# ---------------------------------------------------------------- text plates (Pillow)

def font(size):
    return ImageFont.truetype(str(FONT), size)


def fit(draw, text, width, largest=110, smallest=44):
    for size in range(largest, smallest, -2):
        f = font(size)
        if max(draw.textlength(line, font=f) for line in text.split("\n")) <= width:
            return f
    return font(smallest)


def plate(text, highlight=(), where="top", size=(W, H), largest=104):
    """A full-frame transparent PNG with the caption on the ink plate (one or two lines), the highlighted words in yellow."""
    image = Image.new("RGBA", size, (0, 0, 0, 0))
    draw = ImageDraw.Draw(image)
    lines = text.split("\n")
    width = size[0] - 2 * MARGIN
    f = fit(draw, text, width - 2 * 50, largest)
    line_height = f.size * 1.08
    height = max(PLATE_HEIGHT * (0.75 if len(lines) == 1 else 1.0), line_height * len(lines) + 70)
    top = {"top": 300, "middle": (size[1] - height) / 2, "bottom": size[1] - 420 - height}[where]
    box = (MARGIN, top, size[0] - MARGIN, top + height)
    draw.rounded_rectangle(box, radius=56, fill=INK + (255,))
    y = top + height / 2 - line_height * (len(lines) - 1) / 2
    space = draw.textlength(" ", font=f)
    for line in lines:
        words = line.split(" ")
        x = (size[0] - draw.textlength(line, font=f)) / 2
        for word in words:
            colour = REWARD if word in highlight else WHITE
            draw.text((x, y), word, font=f, fill=colour, anchor="lm")
            x += draw.textlength(word, font=f) + space
        y += line_height
    return image


def end_card(frame_path, size=(W, H)):
    """The closing card: the last frame blurred and darkened, the icon, the name and the call to action."""
    base = Image.open(frame_path).convert("RGB").resize(size, Image.LANCZOS)
    base = base.filter(ImageFilter.GaussianBlur(28))
    shade = Image.new("RGBA", size, INK + (150,))
    card = Image.alpha_composite(base.convert("RGBA"), shade)
    draw = ImageDraw.Draw(card)
    portrait = size[1] > size[0]
    icon_size = 420 if portrait else 360
    icon = Image.open(ICON).convert("RGBA").resize((icon_size, icon_size), Image.LANCZOS)
    mask = Image.new("L", icon.size, 0)
    ImageDraw.Draw(mask).rounded_rectangle((0, 0, icon_size, icon_size), radius=icon_size // 5, fill=255)
    if portrait:
        icon_xy = ((size[0] - icon_size) // 2, 430)
        text_x, title_y = size[0] / 2, icon_xy[1] + icon_size + 150
        anchor = "mm"
        width = size[0] - 2 * MARGIN
    else:
        icon_xy = (220, (size[1] - icon_size) // 2)
        text_x, title_y = icon_xy[0] + icon_size + 90, size[1] / 2 - 90
        anchor = "lm"
        width = size[0] - text_x - 120
    card.paste(icon, icon_xy, mask)
    title_lines = "Gigabolt:\nRobot Army Run" if portrait else TITLE
    f = fit(draw, title_lines, width, 120)
    for i, line in enumerate(title_lines.split("\n")):
        draw.text((text_x, title_y + i * f.size * 1.05), line, font=f, fill=WHITE, anchor=anchor,
                  stroke_width=6, stroke_fill=INK)
    cta_y = title_y + len(title_lines.split("\n")) * f.size * 1.05 + (40 if portrait else 30)
    cf = fit(draw, CTA, width, 84, 40)
    cta_w = draw.textlength(CTA, font=cf)
    pad_x, pad_y = 48, 26
    if portrait:
        box = (text_x - cta_w / 2 - pad_x, cta_y - cf.size / 2 - pad_y, text_x + cta_w / 2 + pad_x, cta_y + cf.size / 2 + pad_y)
    else:
        box = (text_x - 6, cta_y - cf.size / 2 - pad_y, text_x + cta_w + 2 * pad_x - 6, cta_y + cf.size / 2 + pad_y)
    draw.rounded_rectangle(box, radius=int((box[3] - box[1]) / 2), fill=REWARD + (255,))
    draw.text(((box[0] + box[2]) / 2, (box[1] + box[3]) / 2), CTA, font=cf, fill=INK, anchor="mm")
    return card.convert("RGB")


# ---------------------------------------------------------------- ffmpeg

def run(ffmpeg, args):
    command = [ffmpeg, "-hide_banner", "-loglevel", "error", "-y"] + [str(a) for a in args]
    result = subprocess.run(command, capture_output=True, text=True)
    if result.returncode != 0:
        raise SystemExit(f"ffmpeg failed ({result.returncode}):\n{' '.join(map(str, command))}\n{result.stderr[-3000:]}")


def has_audio(ffmpeg, movie):
    probe = subprocess.run([ffmpeg, "-hide_banner", "-i", str(movie)], capture_output=True, text=True)
    return "Audio:" in probe.stderr


def cut(ffmpeg, take, start, end, speed, freeze, target, frame=None, audio=True):
    """One piece of a take: [start, end) at the given speed, the last frame held `freeze` seconds; 1080x1920 30 fps with
    the take's sound (sped up with it, silent when the speed is outside 0.5-2), or silence."""
    length = end - start
    vf = f"trim=start={start:.3f}:end={end:.3f},setpts=(PTS-STARTPTS)/{speed},fps={FPS},scale={W}:{H}:flags=lanczos"
    if freeze > 0:
        vf += f",tpad=stop_mode=clone:stop_duration={freeze:.3f}"
    out_length = length / speed + freeze
    graph = f"[0:v]{vf},format=yuv420p[v]"
    keep_sound = audio and has_audio(ffmpeg, take.movie) and 0.5 <= speed <= 2.0
    if keep_sound:
        af = f"atrim=start={start:.3f}:end={end:.3f},asetpts=PTS-STARTPTS"
        if speed != 1:
            af += f",atempo={speed}"
        af += f",apad=whole_dur={out_length:.3f},atrim=end={out_length:.3f},aresample=48000,aformat=channel_layouts=stereo"
        graph += f";[0:a]{af}[a]"
        inputs = ["-i", take.movie]
    else:
        graph += f";[1:a]atrim=end={out_length:.3f}[a]"
        inputs = ["-i", take.movie, "-f", "lavfi", "-i", "anullsrc=r=48000:cl=stereo"]
    run(ffmpeg, inputs + ["-filter_complex", graph, "-map", "[v]", "-map", "[a]", "-t", f"{out_length:.3f}",
                          "-c:v", "libx264", "-preset", "medium", "-crf", "16", "-c:a", "pcm_s16le", target.with_suffix(".mkv")])
    return out_length


def still(ffmpeg, image, seconds, target):
    run(ffmpeg, ["-loop", "1", "-framerate", FPS, "-i", image, "-f", "lavfi", "-i", "anullsrc=r=48000:cl=stereo",
                 "-t", f"{seconds:.3f}", "-vf", "format=yuv420p", "-c:v", "libx264", "-preset", "medium", "-crf", "16",
                 "-c:a", "pcm_s16le", target.with_suffix(".mkv")])


def grab(ffmpeg, movie, seconds, target):
    run(ffmpeg, ["-ss", f"{seconds:.3f}", "-i", movie, "-frames:v", "1", target])


def concat(ffmpeg, pieces, target):
    listing = target.with_suffix(".txt")
    listing.write_text("".join(f"file '{p.with_suffix('.mkv').as_posix()}'\n" for p in pieces), encoding="utf-8")
    run(ffmpeg, ["-f", "concat", "-safe", "0", "-i", listing, "-c", "copy", target.with_suffix(".mkv")])


def finish(ffmpeg, body, overlays, music, length, target, size=(W, H)):
    """The text plates over the cut, the music under the takes' sound, encoded for the networks."""
    inputs = ["-i", body.with_suffix(".mkv"), "-stream_loop", "-1", "-i", music]
    chain = "[0:v]"
    graph = []
    for i, (png, start, end) in enumerate(overlays):
        inputs += ["-loop", "1", "-framerate", FPS, "-t", f"{length:.3f}", "-i", png]
        fade_in = f"fade=t=in:st={start:.3f}:d=0.15:alpha=1"
        fade_out = f"fade=t=out:st={max(start, end - 0.15):.3f}:d=0.15:alpha=1"
        graph.append(f"[{i + 2}:v]format=rgba,{fade_in},{fade_out}[o{i}]")
        label = f"[v{i}]"
        graph.append(f"{chain}[o{i}]overlay=0:0:enable='between(t,{start:.3f},{end:.3f})'{label}")
        chain = label
    graph.append(f"{chain}format=yuv420p[v]")
    graph.append(f"[1:a]atrim=end={length:.3f},volume={MUSIC_VOLUME},afade=t=out:st={length - 1.2:.3f}:d=1.2[m]")
    graph.append(f"[0:a]volume={SFX_VOLUME}[s]")
    graph.append("[m][s]amix=inputs=2:duration=first:normalize=0,alimiter=limit=0.95[a]")
    run(ffmpeg, inputs + ["-filter_complex", ";".join(graph), "-map", "[v]", "-map", "[a]", "-t", f"{length:.3f}",
                          "-r", FPS, "-c:v", "libx264", "-preset", "slow", "-crf", "19", "-profile:v", "high",
                          "-pix_fmt", "yuv420p", "-c:a", "aac", "-b:a", "160k", "-ar", "48000",
                          "-movflags", "+faststart", target])


def wide(ffmpeg, portrait, target):
    """The store video's 16:9 frame: the portrait cut in the middle over a blurred, darkened copy of itself."""
    graph = ("[0:v]split[a][b];[a]scale=1920:-2,crop=1920:1080,gblur=sigma=40,eq=brightness=-0.12[bg];"
             "[b]scale=-2:1080[fg];[bg][fg]overlay=(W-w)/2:0,format=yuv420p[v]")
    run(ffmpeg, ["-i", portrait.with_suffix(".mkv"), "-filter_complex", graph, "-map", "[v]", "-map", "0:a",
                 "-c:v", "libx264", "-preset", "medium", "-crf", "16", "-c:a", "copy", target.with_suffix(".mkv")])


# ---------------------------------------------------------------- one video

def make(ffmpeg, video, takes, out, work):
    name = video["name"]
    landscape = video.get("landscape", False)
    size = (1920, 1080) if landscape else (W, H)
    pieces, t = [], 0.0
    marks = {}
    looks = []
    for i, piece in enumerate(video["cuts"]):
        take = takes[piece["take"]]
        start, end = take.at(piece["from"]), take.at(piece["to"])
        if end <= start:
            raise SystemExit(f"{name}: cut {i} from {piece['from']} ({start:.2f}) to {piece['to']} ({end:.2f}) is empty")
        start, end = max(0.0, start), min(take.duration, end)
        target = work / f"{name}-{i:02}"
        length = cut(ffmpeg, take, start, end, piece.get("speed", 1.0), piece.get("freeze", 0.0), target,
                     audio=piece.get("sound", True))
        marks[i] = t
        if "mark" in piece:
            marks[piece["mark"]] = t
        if video.get("look_labels"):
            # Each look worn inside this cut gets its name on screen while it is worn (to the next look or the cut's end).
            speed = piece.get("speed", 1.0)
            worn = [m for m in take.moments if m["kind"] == "look" and start <= m["t"] < end]
            for k, m in enumerate(worn):
                until = worn[k + 1]["t"] if k + 1 < len(worn) else end
                looks.append((t + (m["t"] - start) / speed + 0.1, (until - m["t"]) / speed - 0.2, m["detail"]))
        pieces.append(target)
        t += length
    body_length = t
    last = work / f"{name}-last.png"
    grab(ffmpeg, pieces[-1].with_suffix(".mkv"), max(0.0, length - 0.1), last)
    card = work / f"{name}-card.png"
    end_card(last, size).save(card)
    closing = work / f"{name}-zz"
    still(ffmpeg, card, CTA_SECONDS, closing)
    pieces.append(closing)
    total = body_length + CTA_SECONDS
    body = work / f"{name}-body"
    concat(ffmpeg, pieces, body)
    if landscape:
        flat = work / f"{name}-wide"
        wide(ffmpeg, body, flat)
        body = flat
    texts = list(video.get("texts", []))
    hook_end = max((x["seconds"] for x in texts if x.get("at", 0) == 0), default=0.0)
    for at, seconds, pair in looks:
        if at >= hook_end:
            label = lote01.LOOK_NAMES.get(pair, pair.upper())
            texts.append({"text": label, "highlight": label.split(" ")[:1], "start": at, "seconds": seconds,
                          "where": "bottom", "size": 84})
    overlays = []
    for j, text in enumerate(texts):
        if text["at"] not in marks if "at" in text else False:
            raise SystemExit(f"{name}: text '{text['text']}' is placed at '{text['at']}', which no cut marks")
        start = text["start"] if "start" in text else marks.get(text.get("at", 0), 0.0) + text.get("offset", 0.0)
        end = min(start + text.get("seconds", 2.0), body_length)
        png = work / f"{name}-text{j:02}.png"
        plate(text["text"], text.get("highlight", ()), text.get("where", "top"), size, text.get("size", 104)).save(png)
        overlays.append((png, start, end))
    music = AUDIO / video.get("music", "RunLoop.wav")
    target = out / f"{name}.mp4"
    finish(ffmpeg, body, overlays, music, total, target, size)
    (out / f"{name}.txt").write_text(lote01.post_text(video, total), encoding="utf-8", newline="\n")
    frames = out / "frames"
    frames.mkdir(exist_ok=True)
    for k, at in enumerate(video.get("samples", [1.0, body_length * 0.6])):
        grab(ffmpeg, target, at, frames / f"{name}-{k}.png")
    return total


def main():
    args = [a for a in sys.argv[1:]]
    ffmpeg = os.environ.get("FFMPEG") or shutil.which("ffmpeg")
    only = None
    if "--ffmpeg" in args:
        i = args.index("--ffmpeg")
        ffmpeg = args[i + 1]
        del args[i:i + 2]
    if "--only" in args:
        i = args.index("--only")
        only = set(args[i + 1].split(","))
        del args[i:i + 2]
    if not ffmpeg:
        raise SystemExit("no ffmpeg: pass --ffmpeg <path> or set FFMPEG")
    folder = pathlib.Path(args[0] if args else "C:/temp/gigabolt-videos/takes")
    out = pathlib.Path(args[1] if len(args) > 1 else "C:/temp/gigabolt-videos")
    out.mkdir(parents=True, exist_ok=True)
    names = {c["take"] for v in lote01.VIDEOS for c in v["cuts"]}
    takes = {n: TakeInfo(folder, n) for n in sorted(names)}
    with tempfile.TemporaryDirectory(prefix="gigabolt-video-") as temp:
        work = pathlib.Path(temp)
        for video in lote01.VIDEOS:
            if only and video["name"][:2] not in only and video["name"] not in only:
                continue
            seconds = make(ffmpeg, video, takes, out, work)
            limit = video.get("limit", (15, 30))
            flag = "" if limit[0] <= seconds <= limit[1] else f"  <-- outside {limit[0]}-{limit[1]} s"
            print(f"{video['name']}.mp4  {seconds:5.1f} s{flag}")


if __name__ == "__main__":
    main()
