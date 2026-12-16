using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace EyesOfTheState.Editor
{
    /// <summary>
    /// Editor window that paints a greybox layout (movement sandbox or the Prototype_Escape level) into a Tilemap,
    /// so the layout can be rebuilt in one click instead of painted by hand. Editor-only; never in a build.
    /// </summary>
    public sealed class GreyboxBuilder : EditorWindow
    {
        private enum Layout
        {
            MovementSandbox,
            PrototypeEscape,
        }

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

        // Prototype_Escape (Task 16). Layout plan: level-design.md. A RectInt is (x, y, width, height) in cells;
        // floor tiles fill y -2..-1 so the floor surface is y = 0. Gaps have a Hazard_Pit below them (scene object).
        private static readonly RectInt[] EscapeBlocks =
        {
            // 1. Ruined street (x -6..30)
            new RectInt(-6, -2, 1, 12),   // left boundary wall, top 10
            new RectInt(-5, -2, 21, 2),   // floor x -5..16
            new RectInt(6, 0, 1, 1),      // rubble, top 1
            new RectInt(11, 0, 1, 1),     // rubble, top 1
            // gap x 16..18
            new RectInt(18, -2, 34, 2),   // floor x 18..52 (street + service corridor)
            new RectInt(22, 0, 4, 1),     // raised step x 22..26, top 1
            new RectInt(26, 0, 4, 2),     // building entrance x 26..30, top 2
            // 2. Service entrance (x 30..52)
            new RectInt(44, 3, 1, 5),     // wall above the door (door fills x 44..45, y 0..3)
            new RectInt(47, 0, 5, 2),     // ledge after the door x 47..52, top 2
            // 3. Security checkpoint (x 52..86)
            new RectInt(52, -2, 24, 2),   // floor x 52..76
            // gap x 76..78
            new RectInt(78, -2, 79, 2),   // floor x 78..157 (sections 3-6A)
            // 4. Residential ruins (x 86..112)
            new RectInt(86, 4, 19, 2),    // ceiling x 86..105, y 4..6 (4 units headroom)
            new RectInt(106, 0, 2, 1),    // rubble x 106..108, top 1
            new RectInt(108, 0, 2, 2),    // rubble x 108..110, top 2
            // 5. Warehouse (x 112..136)
            new RectInt(114, 0, 1, 1),    // crate step to the balcony, top 1
            new RectInt(131, 3, 1, 5),    // back wall y 3..8, passage below it 3 high
            // 6. Container yard (x 136..202)
            new RectInt(157, -2, 5, 5),   // control platform x 157..162, top 3
            // crane gap x 162..176
            new RectInt(176, -2, 5, 5),   // crane landing x 176..181, top 3
            new RectInt(181, -2, 15, 2),  // floor x 181..196
            // bridge pit x 196..202
            // 7. Harbour exit (x 202..233)
            new RectInt(202, -2, 12, 2),  // floor x 202..214
            new RectInt(206, 0, 2, 1),    // ramp x 206..208, top 1
            new RectInt(208, 0, 6, 2),    // ramp x 208..214, top 2
            // gap x 214..216
            new RectInt(216, -2, 16, 4),  // exit platform x 216..232, top 2
            new RectInt(232, -2, 1, 14),  // right boundary wall, top 12
        };

        private static readonly RectInt[] EscapeOneWayBlocks =
        {
            new RectInt(52, 1, 5, 1),     // 3. elevated route x 52..57, top 2
            new RectInt(59, 3, 6, 1),     // 3. x 59..65, top 4
            new RectInt(67, 3, 6, 1),     // 3. x 67..73, top 4
            new RectInt(75, 2, 5, 1),     // 3. x 75..80, top 3 (over the gap)
            new RectInt(115, 1, 11, 1),   // 5. warehouse balcony x 115..126, top 2
            new RectInt(181, 2, 9, 1),    // 6C. catwalk above the last guard x 181..190, top 3
        };

        [SerializeField] private Layout _layout;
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
                "Clears the Tilemap and paints the chosen layout (solid blocks). " +
                "If a One-Way Tilemap is set, it is cleared and gets the layout's one-way platforms.",
                MessageType.Info);

            _layout = (Layout)EditorGUILayout.EnumPopup("Layout", _layout);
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
            bool escape = _layout == Layout.PrototypeEscape;
            Paint(_tilemap, escape ? EscapeBlocks : Blocks);

            if (_oneWayTilemap != null)
            {
                Paint(_oneWayTilemap, escape ? EscapeOneWayBlocks : OneWayBlocks);
            }
        }

        private void Paint(Tilemap tilemap, RectInt[] blocks)
        {
            Undo.RegisterCompleteObjectUndo(tilemap, "Build Greybox");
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
