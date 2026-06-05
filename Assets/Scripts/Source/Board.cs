using Timefall;

namespace Tetris
{
    // Pure-C# model of the play grid: dimensions, the cell<->world mapping, and the occupancy grid
    // that is the collision source of truth (Option B). Each locked slot stores the Entity occupying
    // it (null = empty); the BlockTag entities are the visual layer.
    public class Board
    {
        public const int Columns = 10;
        public const int Rows = 20;          // visible rows
        public const int BufferRows = 2;     // hidden rows above the field, for spawning
        public const int TotalRows = Rows + BufferRows;
        public const float CellZ = 0.0f;

        // [col, row] -> the locked cell entity there, or null.
        private readonly Entity[,] m_Cells = new Entity[Columns, TotalRows];

        // World-space center of cell (col, row). Origin is the board's bottom-left corner.
        public Vector3 CellToWorld(int col, int row) => new Vector3(col + 0.5f, row + 0.5f, CellZ);

        // World-space center of the visible field — used to place the backdrop and camera.
        public Vector3 Center => new Vector3(Columns * 0.5f, Rows * 0.5f, 0.0f);

        // True only if every cell is inside the grid and currently empty.
        public bool CanPlace(IEnumerable<(int col, int row)> cells)
        {
            foreach (var (col, row) in cells)
            {
                if (col < 0 || col >= Columns || row < 0 || row >= TotalRows)
                    return false;
                if (m_Cells[col, row] != null)
                    return false;
            }
            return true;
        }

        // Record a locked cell entity at (col, row).
        public void SetCell(int col, int row, Entity cell) => m_Cells[col, row] = cell;
    }
}
