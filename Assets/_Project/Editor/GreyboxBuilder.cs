using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace EyesOfTheState.Editor
{
    /// <summary>
    /// Editor window that paints the movement-sandbox greybox into a Tilemap, so the layout
    /// can be rebuilt in one click instead of painted by hand. Editor-only; never in a build.
    /// </summary>
    public sealed class GreyboxBuilder : EditorWindow
    {
        // Layout in tile cells (1 cell = 1 unit). Floor surface is at y = 0, so a block
        // starting at y = 0 stands on the floor. Edit these and rebuild to change the level.
        private static readonly RectInt[] Blocks =
        {
            new RectInt(-12, -2, 2, 10),  // left boundary wall
            new RectInt(-10, -2, 24, 2),  // floor up to the gap (x -10..13)
            new RectInt(4, 0, 2, 1),      // step 1 (1 high)
            new RectInt(6, 0, 2, 2),      // step 2 (2 high)
            new RectInt(8, 0, 2, 3),      // step 3 (3 high)
            // gap: x 14..16 (3 tiles), no floor
            new RectInt(17, -2, 15, 2),   // floor after the gap (x 17..31)
            new RectInt(20, 3, 5, 1),     // high ledge, top surface 4 tiles above the floor
            new RectInt(30, 0, 2, 6),     // wall at the right end (6 high)
        };

        // Painted into the separate one-way tilemap (it carries the PlatformEffector2D).
        private static readonly RectInt[] OneWayBlocks =
        {
            new RectInt(-6, 1, 4, 1),     // one-way platform, top surface 2 tiles above the floor (jump height 2.2)
        };

        [SerializeField] private Tilemap _tilemap;
        [SerializeField] private Tilemap _oneWayTilemap;
        [SerializeField] private TileBase _tile;

        [MenuItem("Eyes of the State/Build Greybox Sandbox")]
        private static void Open()
        {
            GetWindow<GreyboxBuilder>("Greybox Builder");
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "Clears the Tilemap and paints the movement sandbox (floor, steps, gap, high ledge, wall). " +
                "If a One-Way Tilemap is set, it is cleared and gets the one-way platform.",
                MessageType.Info);

            _tilemap = (Tilemap)EditorGUILayout.ObjectField("Tilemap", _tilemap, typeof(Tilemap), true);
            _oneWayTilemap = (Tilemap)EditorGUILayout.ObjectField(
                "One-Way Tilemap (optional)", _oneWayTilemap, typeof(Tilemap), true);
            _tile = (TileBase)EditorGUILayout.ObjectField("Tile", _tile, typeof(TileBase), false);

            using (new EditorGUI.DisabledScope(_tilemap == null || _tile == null))
            {
                if (GUILayout.Button("Build"))
                {
                    Build();
                }
            }
        }

        private void Build()
        {
            Paint(_tilemap, Blocks);

            if (_oneWayTilemap != null)
            {
                Paint(_oneWayTilemap, OneWayBlocks);
            }
        }

        private void Paint(Tilemap tilemap, RectInt[] blocks)
        {
            Undo.RegisterCompleteObjectUndo(tilemap, "Build Greybox Sandbox");
            tilemap.ClearAllTiles();

            foreach (RectInt block in blocks)
            {
                foreach (Vector2Int cell in block.allPositionsWithin)
                {
                    tilemap.SetTile(new Vector3Int(cell.x, cell.y, 0), _tile);
                }
            }

            tilemap.CompressBounds();
            EditorUtility.SetDirty(tilemap);
            Debug.Log($"Greybox built: {blocks.Length} block(s) painted into '{tilemap.name}'.", tilemap);
        }
    }
}
