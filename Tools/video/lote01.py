"""Growth plan F6, batch 01: the first 8 short videos (weeks 1-3 of the 3-a-week cadence) and the 30 s store video.

Each video: its cuts from the takes (Claybreak.Tests.TrailerTakes), placed by the moments in <take>.json (see
make_videos.TakeInfo.at for the anchors), the on-screen text (the hook in the first 2 s), the world's music, and the post
text written next to it. On-screen text and post text are in English (the networks' audience; the store's main
language). The post captions follow the plan: short, no "download now"; the call to action is on the closing card.
"""

HASHTAGS_BASE = ["#indiegame", "#mobilegame", "#androidgame"]

VIDEOS = [
    {
        "name": "01-which-gate",
        "week": 1,
        "music": "RunLoop.wav",
        "cuts": [
            {"take": "w1-l6-best", "from": "gate:0-1.7", "to": "gate:0-0.2", "freeze": 0.9},
            {"take": "w1-l6-best", "from": "gate:0-0.2", "to": "gate:2+1.0", "mark": "choice"},
            {"take": "w1-l6-best", "from": "assault-0.3", "to": "assault+4.5", "mark": "assault"},
            {"take": "w1-l6-best", "from": "won-0.6", "to": "giant-pose+1.6", "mark": "won"},
        ],
        "texts": [
            {"text": "WHICH GATE?", "highlight": ["GATE?"], "at": 0, "seconds": 2.5},
            {"text": "MORE ROBOTS =\nBIGGER ATTACK", "highlight": ["ATTACK"], "at": "assault", "seconds": 2.6},
        ],
        "samples": [0.8, 9.0],
        "title": "Which gate would you pick?",
        "caption": "Add or multiply? The army follows your thumb 🤖",
        "description": "Pick the gate that grows your robot army, then send it at the boss machine. "
                       "Gameplay recorded from Gigabolt: Robot Army Run, made by a two-person studio in Portugal.",
        "hashtags": HASHTAGS_BASE + ["#mathgame", "#robots"],
    },
    {
        "name": "02-from-1-to-300",
        "week": 1,
        "music": "RunLoopW4.wav",
        "cuts": [
            {"take": "w4-l10-boss", "from": "play+0.3", "to": "army>=300-0.3"},
            {"take": "w4-l10-boss", "from": "army>=300-0.3", "to": "gate:3+1.0", "mark": "cap"},
            {"take": "w4-l10-boss", "from": "card-closed", "to": "card-closed+4.5", "mark": "assault"},
            {"take": "w4-l10-boss", "from": "won-0.5", "to": "giant-pose+1.2"},
        ],
        "texts": [
            {"text": "HOW FAST CAN\nYOU GET 300?", "highlight": ["300?"], "at": 0, "seconds": 2.4},
            {"text": "300 ROBOTS!", "highlight": ["300"], "at": "cap", "seconds": 2.4},
            {"text": "ALL 300 AT ONCE", "highlight": ["300"], "at": "assault", "seconds": 2.4},
        ],
        "samples": [1.0, 7.0],
        "title": "From a handful of robots to 300",
        "caption": "Every gate counts. 300 is the cap 🔥",
        "description": "Math gates multiply the robot army until it hits 300. World 4, the last level, in Gigabolt: "
                       "Robot Army Run.",
        "hashtags": HASHTAGS_BASE + ["#satisfying", "#robots"],
    },
    {
        "name": "03-300-vs-the-machine",
        "week": 1,
        "music": "RunLoopW4.wav",
        "cuts": [
            {"take": "w4-l10-boss", "from": "gate:3-1.0", "to": "assault+0.7"},
            {"take": "w4-l10-boss", "from": "card-closed", "to": "won-1.2", "mark": "push"},
            {"take": "w4-l10-boss", "from": "won-1.2", "to": "won+0.6", "speed": 0.5, "mark": "slow"},
            {"take": "w4-l10-boss", "from": "won+0.6", "to": "giant-blow+1.4", "mark": "giant"},
        ],
        "texts": [
            {"text": "300 ROBOTS VS\nTHE KING'S MACHINE", "highlight": ["MACHINE"], "at": 0, "seconds": 2.6},
            {"text": "DOWN IT GOES!", "highlight": ["DOWN"], "at": "slow", "seconds": 2.2},
        ],
        "samples": [1.5, 8.5],
        "title": "300 robots vs the king's machine",
        "caption": "The last level of world 4. Hold to launch 🤖💥",
        "description": "The whole army flies at the boss machine, then the survivors build a giant for the final blow. "
                       "Gigabolt: Robot Army Run.",
        "hashtags": HASHTAGS_BASE + ["#bossfight", "#robots"],
    },
    {
        "name": "04-giga",
        "week": 2,
        "music": "RunLoopW2.wav",
        "cuts": [
            {"take": "w2-l10-boss", "from": "won-1.2", "to": "giant-pose-0.4", "mark": "build"},
            {"take": "w2-l10-boss", "from": "giant-pose-0.4", "to": "giant-blow+1.6", "mark": "pose"},
            {"take": "w1-l6-best", "from": "won-0.4", "to": "giant-pose+1.2", "mark": "again"},
        ],
        "texts": [
            {"text": "WAIT FOR IT...", "highlight": ["IT..."], "at": 0, "seconds": 2.4},
            {"text": "GIGA!", "highlight": ["GIGA!"], "at": "pose", "seconds": 1.8, "size": 140},
            {"text": "EVERY ROBOT\nBECOMES A PIECE", "highlight": ["PIECE"], "at": "again", "seconds": 2.6},
        ],
        "samples": [1.2, 5.0],
        "title": "The survivors build a giant",
        "caption": "Every robot that survives becomes a piece of the giant 🤖",
        "description": "After the attack, the surviving robots fly into place and build a giant Bibopzi. "
                       "Gigabolt: Robot Army Run.",
        "hashtags": HASHTAGS_BASE + ["#satisfying", "#robots"],
    },
    {
        "name": "05-wrong-gates",
        "week": 2,
        "music": "RunLoopW2.wav",
        "cuts": [
            {"take": "w2-l4-worst", "from": "gate:0-1.6", "to": "gate:0-0.2", "freeze": 0.8},
            {"take": "w2-l4-worst", "from": "gate:0-0.2", "to": "assault+0.2", "mark": "run"},
            {"take": "w2-l4-worst", "from": "end-9", "to": "end", "mark": "end"},
        ],
        "texts": [
            {"text": "WHAT IF YOU PICK\nEVERY WRONG GATE?", "highlight": ["WRONG"], "at": 0, "seconds": 2.4},
            {"text": "THE ARMY\nKEEPS SHRINKING", "highlight": ["SHRINKING"], "at": "run", "offset": 2.0, "seconds": 2.6},
            {"text": "ONE MORE TRY?", "highlight": ["TRY?"], "at": "end", "offset": 4.0, "seconds": 3.0},
        ],
        "samples": [0.8, 6.0],
        "title": "What happens if you pick every wrong gate",
        "caption": "We picked the worst gate every time. It went as well as you think 😅",
        "description": "A run where every choice is the wrong one: the army shrinks and the machine wins. "
                       "Gigabolt: Robot Army Run.",
        "hashtags": HASHTAGS_BASE + ["#gamefail", "#robots"],
    },
    {
        "name": "06-paint-your-army",
        "week": 2,
        "music": "RunLoopW3.wav",
        "cuts": [
            {"take": "w3-l8-looks", "from": "look#0-0.1", "to": "look#5+2.1", "mark": "looks"},
            {"take": "w3-l8-looks", "from": "assault", "to": "assault+3.5"},
        ],
        "texts": [
            {"text": "PICK YOUR\nARMY'S LOOK", "highlight": ["LOOK"], "at": 0, "seconds": 2.1},
        ],
        "look_labels": True,
        "samples": [1.0, 5.5],
        "title": "Same army, six looks",
        "caption": "Paints and hats for the whole robot army. Which one is yours? 🎨",
        "description": "Every paint and hat is worn by all 300 robots at once. Gigabolt: Robot Army Run.",
        "hashtags": HASHTAGS_BASE + ["#robots", "#cute"],
    },
    {
        "name": "07-boss-and-chest",
        "week": 3,
        "music": "RunLoopW2.wav",
        "cuts": [
            {"take": "w2-l10-boss", "from": "card-closed", "to": "card-closed+4.5"},
            {"take": "w2-l10-boss", "from": "won-1.5", "to": "won+1.5"},
            {"take": "w2-l10-boss", "from": "giant-blow-0.8", "to": "giant-blow+0.8"},
            {"take": "w2-l10-boss", "from": "chest-open-3.2", "to": "chest-open+2.2", "mark": "chest"},
        ],
        "texts": [
            {"text": "BEAT THE BOSS,\nOPEN THE CHEST", "highlight": ["CHEST"], "at": 0, "seconds": 2.4},
            {"text": "WHAT'S INSIDE?", "highlight": ["INSIDE?"], "at": "chest", "offset": 0.5, "seconds": 3.0, "where": "bottom"},
        ],
        "samples": [1.2, 11.0],
        "title": "Boss down, chest open",
        "caption": "Every third chest has a new look inside 🎁",
        "description": "World 2's boss machine falls, then the chest opens on the result card. Gigabolt: Robot Army Run.",
        "hashtags": HASHTAGS_BASE + ["#bossfight", "#robots"],
    },
    {
        "name": "08-four-worlds",
        "week": 3,
        "music": "RunLoopW3.wav",
        "cuts": [
            {"take": "w1-l6-best", "from": "gate:0-1.0", "to": "gate:0+3.0", "mark": "w1"},
            {"take": "w2-l4-worst", "from": "gate:1-1.0", "to": "gate:1+3.0", "mark": "w2"},
            {"take": "w3-l5-best", "from": "gate:1-1.0", "to": "gate:1+3.0", "mark": "w3"},
            {"take": "w4-l10-boss", "from": "gate:2-1.0", "to": "gate:2+3.0", "mark": "w4"},
            {"take": "w4-l10-boss", "from": "card-closed", "to": "card-closed+3.0"},
        ],
        "texts": [
            {"text": "4 WORLDS.\nWHICH IS YOURS?", "highlight": ["YOURS?"], "at": 0, "seconds": 2.4},
            {"text": "WORLD 2", "highlight": ["2"], "at": "w2", "seconds": 1.8, "where": "top"},
            {"text": "WORLD 3", "highlight": ["3"], "at": "w3", "seconds": 1.8, "where": "top"},
            {"text": "WORLD 4", "highlight": ["4"], "at": "w4", "seconds": 1.8, "where": "top"},
        ],
        "samples": [1.0, 9.0],
        "title": "Four worlds, one robot army",
        "caption": "Which world would you play first? 1, 2, 3 or 4? 🌍",
        "description": "Forty levels in four worlds, each with its own track, traps and boss machine. "
                       "Gigabolt: Robot Army Run.",
        "hashtags": HASHTAGS_BASE + ["#gamedev", "#robots"],
    },
    {
        "name": "loja-30s",
        "week": 0,
        "landscape": True,
        "limit": (29, 31),
        "music": "RunLoopW4.wav",
        "cuts": [
            {"take": "w1-l6-best", "from": "gate:0-1.2", "to": "gate:1+1.2", "mark": "gates"},
            {"take": "w4-l10-boss", "from": "play+0.5", "to": "army>=300+1.5", "mark": "grow"},
            {"take": "w4-l10-boss", "from": "card-closed", "to": "card-closed+4.5", "mark": "assault"},
            {"take": "w4-l10-boss", "from": "won-1.5", "to": "won+0.5"},
            {"take": "w2-l10-boss", "from": "won", "to": "giant-pose+1.0", "mark": "giant"},
            {"take": "w2-l10-boss", "from": "chest-open-2.8", "to": "chest-open+1.8", "mark": "chest"},
        ],
        "texts": [
            {"text": "PICK THE RIGHT GATE", "highlight": ["GATE"], "at": "gates", "seconds": 2.6, "size": 80},
            {"text": "GROW AN ARMY OF 300", "highlight": ["300"], "at": "grow", "seconds": 2.6, "size": 80},
            {"text": "STORM THE KING'S MACHINE", "highlight": ["MACHINE"], "at": "assault", "seconds": 2.6, "size": 80},
            {"text": "BUILD THE GIANT", "highlight": ["GIANT"], "at": "giant", "seconds": 2.4, "size": 80},
        ],
        "samples": [2.0, 15.0],
        "title": "Gigabolt: Robot Army Run - gameplay (store video)",
        "caption": "",
        "description": "Gameplay of Gigabolt: Robot Army Run. Pick the gates that grow your robot army, storm the "
                       "king's machine and build the giant. For the Google Play store page (YouTube link in Main store "
                       "listing > Video).",
        "hashtags": [],
    },
]

LOOK_NAMES = {
    "mint-chip/chef": "MINT CHIP + CHEF HAT",
    "sorbet/heli": "SORBET + HELI HAT",
    "blueprint/fire": "BLUEPRINT + FIRE HAT",
    "banana/-": "BANANA",
    "grape/chef": "GRAPE + CHEF HAT",
    "bubble-pop/heli": "BUBBLE POP + HELI HAT",
}


def post_text(video, seconds):
    """The text file next to each video: what the user pastes when posting (title, caption, description, hashtags)."""
    lines = [
        f"FILE: {video['name']}.mp4",
        f"LENGTH: {seconds:.1f} s",
        f"FORMAT: {'16:9 1920x1080' if video.get('landscape') else '9:16 1080x1920'}, 30 fps",
        f"SUGGESTED WEEK: {video['week']}" if video["week"] else "USE: Google Play store page video (upload to the studio's YouTube channel, then paste the link in the Play Console)",
        "",
        f"TITLE: {video['title']}",
    ]
    if video["caption"]:
        lines.append(f"CAPTION: {video['caption']}")
    lines += [
        "",
        "DESCRIPTION:",
        video["description"],
        "Free on Google Play: search \"Gigabolt: Robot Army Run\".",
        "",
    ]
    if video["hashtags"]:
        lines.append("HASHTAGS: " + " ".join(video["hashtags"]))
        lines.append("")
    lines += [
        "NOTES: gameplay recorded from the game itself (trailer mode, no AI). Music and sounds are the game's own.",
        "Mark as original content. Link to the Play listing goes in the profile bio.",
    ]
    return "\n".join(lines) + "\n"
