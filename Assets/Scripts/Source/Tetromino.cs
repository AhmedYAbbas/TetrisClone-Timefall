using Timefall;

namespace Tetris
{
    public enum PieceType { I, O, T, S, Z, J, L }

    // Box-local piece data. Each piece lives in an N x N bounding box (I=4, O=2, others=3); state-0
    // offsets are (x, y) cells within the box (x right, y up). Rotation rotates those offsets 90 deg
    // clockwise about the box center, which stays exact and on-grid for every box size — this is how
    // SRS handles the I-piece's off-cell pivot without floats. The piece anchor is the box's
    // bottom-left cell, so an absolute cell = anchor + rotated offset.
    public static class Tetromino
    {
        public static int BoxSize(PieceType type) => type switch
        {
            PieceType.I => 4,
            PieceType.O => 2,
            _ => 3,
        };

        public static (int x, int y)[] SpawnOffsets(PieceType type) => type switch
        {
            PieceType.I => new[] { (0, 2), (1, 2), (2, 2), (3, 2) },
            PieceType.O => new[] { (0, 0), (1, 0), (0, 1), (1, 1) },
            PieceType.T => new[] { (0, 1), (1, 1), (2, 1), (1, 2) },
            PieceType.S => new[] { (0, 1), (1, 1), (1, 2), (2, 2) },
            PieceType.Z => new[] { (0, 2), (1, 2), (1, 1), (2, 1) },
            PieceType.J => new[] { (0, 2), (0, 1), (1, 1), (2, 1) },
            PieceType.L => new[] { (2, 2), (0, 1), (1, 1), (2, 1) },
            _ => new[] { (0, 0), (0, 0), (0, 0), (0, 0) },
        };

        // State-0 offsets rotated 90 deg CW about the box center, `rotation` times (0..3).
        public static (int x, int y)[] RotatedOffsets(PieceType type, int rotation)
        {
            int n = BoxSize(type);
            (int x, int y)[] baseOffsets = SpawnOffsets(type);
            var result = new (int x, int y)[4];
            for (int i = 0; i < 4; i++)
            {
                var (x, y) = baseOffsets[i];
                for (int k = 0; k < rotation; k++)
                    (x, y) = (y, (n - 1) - x); // 90 deg clockwise about the box center
                result[i] = (x, y);
            }
            return result;
        }

        // Absolute grid cells the piece occupies in the given rotation with its anchor at (col, row).
        public static IEnumerable<(int col, int row)> CellsAt(PieceType type, int rotation, int anchorCol, int anchorRow)
        {
            foreach (var (x, y) in RotatedOffsets(type, rotation))
                yield return (anchorCol + x, anchorRow + y);
        }

        public static Vector4 Color(PieceType type) => type switch
        {
            PieceType.I => new Vector4(0.0f, 0.85f, 0.95f, 1f), // cyan
            PieceType.O => new Vector4(0.95f, 0.85f, 0.0f, 1f), // yellow
            PieceType.T => new Vector4(0.6f, 0.1f, 0.8f, 1f),   // purple
            PieceType.S => new Vector4(0.1f, 0.8f, 0.2f, 1f),   // green
            PieceType.Z => new Vector4(0.9f, 0.15f, 0.15f, 1f), // red
            PieceType.J => new Vector4(0.15f, 0.3f, 0.9f, 1f),  // blue
            PieceType.L => new Vector4(0.95f, 0.55f, 0.1f, 1f), // orange
            _ => new Vector4(1f, 1f, 1f, 1f),
        };
    }
}
