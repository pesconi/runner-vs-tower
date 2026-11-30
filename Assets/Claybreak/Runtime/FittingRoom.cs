using UnityEngine;

namespace Claybreak
{
    /// <summary>
    /// D40.3 (user decision 2026-11-29, option A): the shop's fitting room. On the PAINTS and HATS tabs a card shows the
    /// leader spinning in the look the player tapped (a first tap on an item not owned tries it on, a second buys it). The
    /// leader stands on a stage on the ground behind the start line (the toon shaders do not draw it high above the level),
    /// alone within the fitting camera's short far plane, and the camera draws it into a render texture made by the scene
    /// builder (nothing is created while playing). Data for the builder and the flow.
    /// </summary>
    public static class FittingRoom
    {
        /// <summary>Where the leader stands while the fitting room is shown: behind the start line, nothing else near it.</summary>
        public static readonly Vector3 Spot = new Vector3(0f, 0f, -50f);

        /// <summary>The fitting camera relative to the spot: in front of the leader (its face is toward +z), at chest height.</summary>
        public static readonly Vector3 CameraOffset = new Vector3(0f, 1.3f, 5f);

        /// <summary>Height above the spot the camera looks at (meters).</summary>
        public const float LookHeight = 1.2f;

        /// <summary>The camera's vertical field of view (degrees): the largest leader with its hat and hop, head to toe.</summary>
        public const float Fov = 36f;

        /// <summary>The room's backdrop: a soft sky, apart from the card's cream and from every paint.</summary>
        public static readonly Color Backdrop = new Color(0.78f, 0.86f, 0.96f);

        /// <summary>Past this distance the fitting camera draws nothing (meters): only the leader is that close to it.</summary>
        public const float FarClip = 12f;

        /// <summary>The leader's size in the fitting room (the largest run step).</summary>
        public static float Scale => LeaderTiers.Largest;

        /// <summary>Spin of the leader (radians per second).</summary>
        public const float Spin = 1.4f;

        /// <summary>The render texture's size (pixels): the card's proportions.</summary>
        public const int TextureWidth = 688;

        public const int TextureHeight = 320;

        /// <summary>The tabs that show the fitting room.</summary>
        public static bool Shows(ShopTab tab)
        {
            return tab == ShopTab.Skins || tab == ShopTab.Shapes;
        }
    }
}
