using Claybreak.Editor;
using JungleDegree.StudioKit.Toon;
using NUnit.Framework;
using UnityEngine;

namespace Claybreak.Tests
{
    /// <summary>
    /// RT-6t.6a: the world palettes are the user's exact values (docs/direcao-visual-crowd.md, section 1.1, copied here as
    /// the record), the provisional fourth one is section 5.1's, and every palette is complete and valid.
    /// </summary>
    public sealed class PaletteContentTests
    {
        // Sky top, sky bottom, fog, ground, track, stripe, crowd, tree (2 tones), trunk, rock, UI accent, UI ink.
        // D41.3 = A (2026-11-30, "A, parque de manhã") replaced the RT-6v3.3 night palettes with daylight ones (git history keeps them).
        private static readonly string[][] Approved =
        {
            new[] { "#5bb8f5", "#c4e8ff", "#c4e8ff", "#7ccb5c", "#fbf7ee", "#efe6d4", "#ff2e9a", "#3d9b47", "#93da62", "#9a6a44", "#f2ecdc", "#ff6f91", "#3b2f4a" },
            new[] { "#3fb6e8", "#d2f3f7", "#d2f3f7", "#e9d98f", "#fbf8f1", "#efe8da", "#f0600a", "#2f9a78", "#86d6a2", "#9a6a44", "#f7e7c4", "#f26a5a", "#2d2448" },
            new[] { "#86ccff", "#ffe0ef", "#ffe0ef", "#96dcb4", "#fdfaf4", "#f1e9ea", "#a03cff", "#49b37f", "#b2eec6", "#b07a5a", "#ffc6dc", "#2fa7e6", "#24435a" },
            new[] { "#6cbcf2", "#86b0d6", "#86b0d6", "#2f7a9e", "#1c2030", "#272c3e", "#9be21c", "#2f8a6a", "#7fc9a5", "#6a5a52", "#cfdff2", "#ff8a5c", "#22313f" },
        };

        [Test]
        public void OnePalettePerWorldWithTheApprovedValues()
        {
            PaletteDefinition[] palettes = PaletteContent.Palettes;
            Assert.AreEqual(WorldContent.Worlds.Length, palettes.Length);
            CollectionAssert.AreEqual(new[] { "Pastel", "PorDoSol", "Doce", "Aurora" }, System.Array.ConvertAll(palettes, p => p.Name));
            for (int w = 0; w < palettes.Length; w++)
            {
                string[] hex = palettes[w].Hex;
                for (int i = 0; i < Approved[w].Length; i++)
                {
                    Assert.AreEqual(Approved[w][i], hex[i], $"{palettes[w].Name} {ToonPalette.ColorNames[i]}");
                }

                Assert.AreEqual(40f, palettes[w].FogStart);
                Assert.AreEqual(180f, palettes[w].FogEnd);
            }
        }

        [Test]
        public void EveryPaletteParsesAndValidates()
        {
            foreach (PaletteDefinition definition in PaletteContent.Palettes)
            {
                Color[] colors = PaletteContent.Colors(definition);
                var palette = ScriptableObject.CreateInstance<ToonPalette>();
                try
                {
                    palette.EditorAssign(colors, definition.FogStart, definition.FogEnd);
                    Assert.IsNull(palette.Validate(), definition.Name);
                    Assert.AreEqual(definition.Crowd, "#" + ColorUtility.ToHtmlStringRGB(palette.Crowd).ToLowerInvariant());
                }
                finally
                {
                    Object.DestroyImmediate(palette);
                }
            }
        }

        [Test]
        public void TheWorldCrowdColorsAreAllDifferent()
        {
            PaletteDefinition[] palettes = PaletteContent.Palettes;
            for (int a = 0; a < palettes.Length; a++)
            {
                for (int b = a + 1; b < palettes.Length; b++)
                {
                    Assert.AreNotEqual(palettes[a].Crowd, palettes[b].Crowd, $"{palettes[a].Name} and {palettes[b].Name}");
                }
            }
        }
    }
}
