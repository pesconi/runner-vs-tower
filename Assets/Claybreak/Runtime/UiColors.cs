using JungleDegree.StudioKit.UI;
using UnityEngine;

namespace Claybreak
{
    /// <summary>
    /// RT-6t.17: the menu colors, the toon pastel direction of the prototype (docs/reference/crowd-proto.html) and the
    /// world palettes, brightened so white outlined text stays readable on every button. One source for the scene builder
    /// and the screens that recolor buttons at run time. The colors with a role (main action, reward, danger, unavailable,
    /// ink, card, veil) are the studio standard of the kit (<see cref="UiRoleColors"/>, K.v4d); the others are this game's.
    /// </summary>
    public static class UiColors
    {
        /// <summary>The colors by role, as the kit's interface builders take them.</summary>
        public static readonly UiRoleColors Roles = UiRoleColors.Studio;

        /// <summary>The main action (PLAY, NEXT, buy): the prototype's orange.</summary>
        public static readonly Color Primary = Roles.Primary;
        /// <summary>The prototype's coral: titles and the selected tab.</summary>
        public static readonly Color Coral = Roles.Danger;
        public static readonly Color Mint = Hex(0x3ccf91);
        public static readonly Color Sky = Hex(0x4fb6f5);
        public static readonly Color Lilac = Hex(0xa77be0);
        public static readonly Color Pink = Hex(0xff6f91);
        public static readonly Color Gold = Roles.Reward;
        /// <summary>Light cards and the cancel / back buttons.</summary>
        public static readonly Color Cream = Roles.Card;
        public static readonly Color CardBorder = Hex(0xf4b4c8);
        /// <summary>Dark text on light faces and the text outline.</summary>
        public static readonly Color Ink = Roles.Ink;
        /// <summary>A button that cannot be pressed now (the price stays readable on it).</summary>
        public static readonly Color Unavailable = Roles.Unavailable;
        /// <summary>The veil over the level behind a menu (ink, so the level shows through tinted, not black).</summary>
        public static readonly Color Veil = Roles.Veil;

        public static Color WithAlpha(Color color, float alpha) => UiRoleColors.WithAlpha(color, alpha);

        private static Color Hex(int rgb) => UiRoleColors.Hex(rgb);
    }
}
