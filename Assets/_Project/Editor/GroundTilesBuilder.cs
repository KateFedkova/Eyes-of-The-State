using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace EyesOfTheState.Editor
{
    /// <summary>
    /// Editor window that (1) builds Rule Tiles from the sliced ground and one-way sheets and
    /// (2) swaps the greybox tile for them in the level's Tilemaps, keeping every painted cell.
    /// </summary>
    public sealed class GroundTilesBuilder : EditorWindow
    {
        private const string GroundSheetPath = "Assets/_Project/Art/Environment/Tiles/Tiles_Ground.png";
        private const string OneWaySheetPath = "Assets/_Project/Art/Environment/Tiles/Tiles_OneWay.png";
        private const string GroundRuleTilePath = "Assets/_Project/Art/Environment/Tiles/Ground_RuleTile.asset";
        private const string OneWayRuleTilePath = "Assets/_Project/Art/Environment/Tiles/OneWay_RuleTile.asset";

        private const int Any = 0;
        private const int Yes = RuleTile.TilingRuleOutput.Neighbor.This;
        private const int No = RuleTile.TilingRuleOutput.Neighbor.NotThis;

        // Neighbour order used by every rule below: up, down, left, right.
        private static readonly List<Vector3Int> Neighbours = new()
        {
            new Vector3Int(0, 1, 0), new Vector3Int(0, -1, 0), new Vector3Int(-1, 0, 0), new Vector3Int(1, 0, 0),
        };

        [SerializeField] private TileBase _oldTile;
        [SerializeField] private Tilemap _groundTilemap;
        [SerializeField] private Tilemap _oneWayTilemap;

        [MenuItem("Eyes of the State/Ground Tiles")]
        private static void Open()
        {
            GetWindow<GroundTilesBuilder>("Ground Tiles");
        }

        private void OnGUI()
        {
            EditorGUILayout.LabelField("1. Rule Tiles", EditorStyles.boldLabel);
            EditorGUILayout.HelpBox(
                "Creates (or updates) Ground_RuleTile and OneWay_RuleTile next to the sliced sheets in Art/Environment/Tiles.",
                MessageType.None);
            if (GUILayout.Button("Create / Update Rule Tiles")) CreateRuleTiles();

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("2. Replace the greybox tile in the level", EditorStyles.boldLabel);
            _oldTile = (TileBase)EditorGUILayout.ObjectField("Old Tile", _oldTile, typeof(TileBase), false);
            _groundTilemap = (Tilemap)EditorGUILayout.ObjectField("Ground Tilemap", _groundTilemap, typeof(Tilemap), true);
            _oneWayTilemap = (Tilemap)EditorGUILayout.ObjectField("One-Way Tilemap", _oneWayTilemap, typeof(Tilemap), true);

            using (new EditorGUI.DisabledScope(_oldTile == null || (_groundTilemap == null && _oneWayTilemap == null)))
            {
                if (GUILayout.Button("Replace Tiles")) ReplaceTiles();
            }
        }

        private static void CreateRuleTiles()
        {
            Sprite[] ground = LoadSprites(GroundSheetPath, 16);
            Sprite[] oneWay = LoadSprites(OneWaySheetPath, 3);
            if (ground == null || oneWay == null) return;

            // Tiles_Ground layout (index = row * 4 + column, row 0 at the top):
            //  0 top-left    1 top       2 top-right    3 single block
            //  4 left        5 fill      6 right        7 column middle
            //  8 bottom-left 9 bottom   10 bottom-right 11 column bottom
            // 12 thin left  13 thin mid 14 thin right   15 column top
            RuleTile groundTile = LoadOrCreate(GroundRuleTilePath);
            groundTile.m_DefaultSprite = ground[5];
            groundTile.m_DefaultColliderType = Tile.ColliderType.Grid;
            groundTile.m_TilingRules = new List<RuleTile.TilingRule>
            {
                // up, down, left, right
                Rule(ground[3], No, No, No, No),
                Rule(ground[12], No, No, No, Yes),
                Rule(ground[13], No, No, Yes, Yes),
                Rule(ground[14], No, No, Yes, No),
                Rule(ground[15], No, Yes, No, No),
                Rule(ground[7], Yes, Yes, No, No),
                Rule(ground[11], Yes, No, No, No),
                Rule(ground[0], No, Yes, No, Yes),
                Rule(ground[1], No, Yes, Yes, Yes),
                Rule(ground[2], No, Yes, Yes, No),
                Rule(ground[4], Yes, Yes, No, Yes),
                Rule(ground[5], Yes, Yes, Yes, Yes),
                Rule(ground[6], Yes, Yes, Yes, No),
                Rule(ground[8], Yes, No, No, Yes),
                Rule(ground[9], Yes, No, Yes, Yes),
                Rule(ground[10], Yes, No, Yes, No),
            };
            Finish(groundTile);

            RuleTile oneWayTile = LoadOrCreate(OneWayRuleTilePath);
            oneWayTile.m_DefaultSprite = oneWay[1];
            oneWayTile.m_DefaultColliderType = Tile.ColliderType.Grid;
            oneWayTile.m_TilingRules = new List<RuleTile.TilingRule>
            {
                Rule(oneWay[0], Any, Any, No, Yes),
                Rule(oneWay[1], Any, Any, Yes, Yes),
                Rule(oneWay[2], Any, Any, Yes, No),
            };
            Finish(oneWayTile);

            AssetDatabase.SaveAssets();
            Debug.Log("Ground Tiles: Ground_RuleTile and OneWay_RuleTile are ready in Art/Environment/Tiles.");
        }

        private void ReplaceTiles()
        {
            var groundTile = AssetDatabase.LoadAssetAtPath<RuleTile>(GroundRuleTilePath);
            var oneWayTile = AssetDatabase.LoadAssetAtPath<RuleTile>(OneWayRuleTilePath);
            if (groundTile == null || oneWayTile == null)
            {
                Debug.LogError("Ground Tiles: create the Rule Tiles first (button 1).");
                return;
            }

            Swap(_groundTilemap, groundTile);
            Swap(_oneWayTilemap, oneWayTile);
        }

        private void Swap(Tilemap tilemap, TileBase newTile)
        {
            if (tilemap == null) return;
            Undo.RegisterCompleteObjectUndo(tilemap, "Replace Greybox Tiles");
            tilemap.SwapTile(_oldTile, newTile);
            tilemap.RefreshAllTiles();
            EditorUtility.SetDirty(tilemap);
            Debug.Log($"Ground Tiles: replaced the old tile on {tilemap.name}.", tilemap);
        }

        private static RuleTile.TilingRule Rule(Sprite sprite, int up, int down, int left, int right)
        {
            return new RuleTile.TilingRule
            {
                m_Sprites = new[] { sprite },
                m_ColliderType = Tile.ColliderType.Grid,
                m_NeighborPositions = new List<Vector3Int>(Neighbours),
                m_Neighbors = new List<int> { up, down, left, right },
            };
        }

        private static Sprite[] LoadSprites(string path, int expected)
        {
            Sprite[] sprites = AssetDatabase.LoadAllAssetsAtPath(path)
                .OfType<Sprite>()
                .OrderBy(s => int.Parse(s.name.Substring(s.name.LastIndexOf('_') + 1)))
                .ToArray();
            if (sprites.Length == expected) return sprites;

            Debug.LogError($"Ground Tiles: expected {expected} sliced sprites in {path}, found {sprites.Length}.");
            return null;
        }

        private static RuleTile LoadOrCreate(string path)
        {
            var tile = AssetDatabase.LoadAssetAtPath<RuleTile>(path);
            if (tile != null) return tile;

            tile = CreateInstance<RuleTile>();
            AssetDatabase.CreateAsset(tile, path);
            return tile;
        }

        private static void Finish(RuleTile tile)
        {
            for (int i = 0; i < tile.m_TilingRules.Count; i++) tile.m_TilingRules[i].m_Id = i;
            EditorUtility.SetDirty(tile);
        }
    }
}
