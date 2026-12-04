"""Audio metrics and the before/after listening page (RT-6v3.9; the sounds are the D50 set since 2026-12-03).

    python Tools/audio/audio_metrics.py                 # table of peak / loudness / duration of the game's clips
    python Tools/audio/audio_metrics.py --page          # also writes docs/audio/v3/escuta.html (open it on the PC or phone)

The measuring and the page are the kit's since K.v4e (studiokit Tools~/audio/sound_metrics.py); this script keeps the
game's folders, texts and list of events. The metrics are the ones the game's validator uses (StyleFacts.ClipFact, same definitions, same targets from the StyleGuide):
  peak       highest sample, dBFS
  loudness   "active RMS": RMS in dBFS over the samples above -40 dBFS (silence and reverb tails do not count), the
             approximate volume of the clip while it sounds
  seconds    duration
Nothing here can say whether a sound is nice: the page exists so a person listens (the model does not hear).
"""
import os
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
# The measuring and the page are the kit's (K.v4e): the repositories sit side by side; STUDIOKIT_AUDIO overrides.
sys.path.insert(0, os.environ.get("STUDIOKIT_AUDIO") or os.path.normpath(
    os.path.join(ROOT, "..", "studiokit", "com.jungledegree.studiokit", "Tools~", "audio")))
import sound_metrics as kit  # noqa: E402

metrics = kit.metrics  # older scripts of this folder call audio_metrics.metrics
AFTER = os.path.join(ROOT, "Assets", "Claybreak", "Content", "Audio")
BEFORE = os.path.join(ROOT, "docs", "audio", "v3", "antes")
PAGE = os.path.join(ROOT, "docs", "audio", "v3", "escuta.html")


# event -> sound, in the order of the style guide's table (Tools mirror of StyleGuideContent.PlayedBy)
EVENTS = {
    "Coin": "compra na loja (dois toques de metal)",
    "GateGood": "passar por portão bom (subida de sintetizador)",
    "GateBad": "portão ruim / perda por obstáculo (queda grave e ruído)",
    "UnitLoss": "unidade destruída (estalo de metal)",
    "ButtonClick": "toque de botão (clique de relé)",
    "ButtonBack": "voltar (clique grave)",
    "CueNumberPop": "número do portão bom pulando",
    "CueKeyWind": "motor arrancando ao começar a fase",
    "CueDock": "peça do Gigabolt encaixando (clunk)",
    "CueDockHeavy": "cabeça do Gigabolt encaixando e pisão do gigante (clunk forte)",
    "Finish": "chegada à linha de tiro",
    "Victory": "vitória",
    "Defeat": "derrota",
    "AdReward": "recompensa de anúncio e presente diário",
    "CueBoss": "ataque do chefe",
    "MenuLoop": "música do menu (si menor, 100 BPM, meio tempo)",
    "RunLoop": "música do mundo 1 (mi menor, 126 BPM)",
    "RunLoopW2": "música do mundo 2 (lá menor, 132 BPM, batida quebrada)",
    "RunLoopW3": "música do mundo 3 (fá sustenido menor, 118 BPM, bigorna e pistões)",
    "RunLoopW4": "música do mundo 4 (ré menor, 140 BPM, mais tensa)",
}


def main():
    rows = kit.table(AFTER, BEFORE)
    if "--page" in sys.argv:
        kit.write_page(
            PAGE, rows, EVENTS, "Gigabolt — escuta do som", "Som do Gigabolt: antes e depois",
            ["Robô de metal (D50): música eletrônica de ação (bumbo forte, baixo de sintetizador, percussão de metal) e efeitos "
             "mecânicos, sem sino, marimba, mola nem confete. Tudo sintetizado por código; nada gerado por IA (D37 = C).",
             "<b>Ouça com fone ou no alto-falante do celular.</b> Diga ao assistente: o que ficou bom, o que soa estranho, "
             "e se a música dos mundos se distingue."],
            "../../../Assets/Claybreak/Content/Audio/", "antes/",
            "Gerado por Tools/audio/audio_metrics.py --page. Os arquivos de &laquo;depois&raquo; ficam em Assets/Claybreak/Content/Audio, "
            "relativos a esta página; abra-a de dentro da pasta do projeto.")
        print("wrote", PAGE)


if __name__ == "__main__":
    main()
