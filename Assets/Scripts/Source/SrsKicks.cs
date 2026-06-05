namespace Tetris
{
    // Official SRS wall-kick offsets, tried in order. Keyed by (fromState, toState) where states
    // are 0, 1=R, 2, 3=L. Coordinates are x=right, y=up (matches the board grid: +y == +row).
    // O never needs kicks. The piece anchor is shifted by the first kick whose rotated cells fit.
    public static class SrsKicks
    {
        private static readonly (int x, int y)[] None = { (0, 0) };

        public static (int x, int y)[] Get(PieceType type, int from, int to)
        {
            if (type == PieceType.O)
                return None;
            return type == PieceType.I ? IKicks(from, to) : JlstzKicks(from, to);
        }

        private static (int x, int y)[] JlstzKicks(int from, int to) => (from, to) switch
        {
            (0, 1) => new[] { (0, 0), (-1, 0), (-1, 1), (0, -2), (-1, -2) },
            (1, 0) => new[] { (0, 0), (1, 0), (1, -1), (0, 2), (1, 2) },
            (1, 2) => new[] { (0, 0), (1, 0), (1, -1), (0, 2), (1, 2) },
            (2, 1) => new[] { (0, 0), (-1, 0), (-1, 1), (0, -2), (-1, -2) },
            (2, 3) => new[] { (0, 0), (1, 0), (1, 1), (0, -2), (1, -2) },
            (3, 2) => new[] { (0, 0), (-1, 0), (-1, -1), (0, 2), (-1, 2) },
            (3, 0) => new[] { (0, 0), (-1, 0), (-1, -1), (0, 2), (-1, 2) },
            (0, 3) => new[] { (0, 0), (1, 0), (1, 1), (0, -2), (1, -2) },
            _ => None,
        };

        private static (int x, int y)[] IKicks(int from, int to) => (from, to) switch
        {
            (0, 1) => new[] { (0, 0), (-2, 0), (1, 0), (-2, -1), (1, 2) },
            (1, 0) => new[] { (0, 0), (2, 0), (-1, 0), (2, 1), (-1, -2) },
            (1, 2) => new[] { (0, 0), (-1, 0), (2, 0), (-1, 2), (2, -1) },
            (2, 1) => new[] { (0, 0), (1, 0), (-2, 0), (1, -2), (-2, 1) },
            (2, 3) => new[] { (0, 0), (2, 0), (-1, 0), (2, 1), (-1, -2) },
            (3, 2) => new[] { (0, 0), (-2, 0), (1, 0), (-2, -1), (1, 2) },
            (3, 0) => new[] { (0, 0), (1, 0), (-2, 0), (1, -2), (-2, 1) },
            (0, 3) => new[] { (0, 0), (-1, 0), (2, 0), (-1, 2), (2, -1) },
            _ => None,
        };
    }
}
