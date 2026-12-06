using System.Collections.Generic;
using JungleDegree.StudioCast;
using JungleDegree.StudioCast.Editor;
using JungleDegree.StudioKit.Toon;
using UnityEditor;
using UnityEngine;

namespace Claybreak.Editor
{
    /// <summary>
    /// D42.2 (studio art standard: D42 = A, D45 = B): the Bibopzi drawn as "stickers". Since the studiokit's K.v4f the frames,
    /// their sheets, the quads and the sticker materials are delivered by the studio cast package's cast
    /// (<see cref="BibopziCast"/>, com.jungledegree.studiocast): this game orders every hat (the shop's shapes, in
    /// <see cref="WorldContent.Shapes"/> order, which is the package's hat order), the crowd sheet, the leader's sheet at twice
    /// the size (the opening shot, the fitting room) and the leader's ink rim, all in <see cref="Folder"/>.
    /// The crowd, the leader, the units in flight and the victory pieces draw those quads with one material on
    /// <c>StudioKit/StickerInstanced</c>, through the kit's instanced draws, unchanged.
    /// </summary>
    public static class StickerArt
    {
        public const string Folder = "Assets/Claybreak/Content/Generated/Stickers";
        public const string MaterialPath = Folder + "/" + BibopziCast.StickerMaterialName;
        public const string LeaderMaterialPath = Folder + "/" + BibopziCast.LeaderMaterialName;
        public const string OutlineMaterialPath = Folder + "/" + BibopziCast.OutlineMaterialName;

        /// <summary>D49: the plates behind the parts of the giant, their border and the sparks of a clunk (unlit, instanced).</summary>
        public const string PartMaterialPath = Folder + "/GigaboltPart.mat";

        public const string ShaderName = ToonShaderIds.StickerInstancedShader; // D42.8: the shader lives in the kit

        /// <summary>The game's pictures from the same frames (shop figures, the docs showcase).</summary>
        public const string FiguresScript = "Tools/art/bibopzi_shop_figures.py";

        /// <summary>What this game orders from the cast: every hat, the crowd and leader sheets and the leader's rim.</summary>
        public static CastOrder Order => new CastOrder { StickerFolder = Folder, LeaderSheet = true, StickerOutline = true };

        /// <summary>How many hats the cast has (the package's row order is the shop's shape order, <see cref="WorldContent.Shapes"/>).</summary>
        public static int HatCount => BibopziHats.All.Length;

        public static string MeshPath(int hat) => BibopziCast.StickerMeshPath(Order, BibopziHats.All[hat]);

        public static Mesh LoadMesh(int hat) => AssetDatabase.LoadAssetAtPath<Mesh>(MeshPath(hat));

        public static void Build()
        {
            BibopziCast.Build(Order);
            ToonLabBuilder.SaveMaterial(PartMaterialPath, Shader.Find("Universal Render Pipeline/Unlit"), material =>
            {
                // One flat color a draw (the plate, its ink border, the sparks), set by the showcase.
                material.SetColor("_BaseColor", VictoryShowcase.PlateInk);
                material.enableInstancing = true;
            });
            AssetDatabase.SaveAssets();
        }

        /// <summary>What is wrong with the delivered assets (empty when the scene can draw the stickers).</summary>
        public static List<string> Problems() => BibopziCast.Problems(Order);
    }
}
