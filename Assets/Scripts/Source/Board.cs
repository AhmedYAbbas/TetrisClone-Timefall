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

        // Clears every full row, drops the rows above down to fill the gaps, and returns how many
        // rows were cleared. One bottom-up compaction pass: each surviving row is packed down to the
        // next write position (its cell entities moved to match), and full rows have their cell
        // entities destroyed (deferred). The grid stays the collision source of truth throughout.
        public int ClearFullRows()
        {
            int cleared = 0;
            int writeRow = 0;

            for (int readRow = 0; readRow < TotalRows; readRow++)
            {
                if (IsRowFull(readRow))
                {
                    // Remove this row: destroy its cell entities and empty the grid slots.
                    for (int c = 0; c < Columns; c++)
                    {
                        m_Cells[c, readRow]?.Destroy();
                        m_Cells[c, readRow] = null;
                    }
                    cleared++;
                }
                else
                {
                    // Surviving row: drop it down to writeRow if any rows below it were cleared.
                    if (writeRow != readRow)
                    {
                        for (int c = 0; c < Columns; c++)
                        {
                            Entity cell = m_Cells[c, readRow];
                            m_Cells[c, writeRow] = cell;
                            m_Cells[c, readRow] = null;
                            if (cell != null)
                                cell.LocalTranslation = CellToWorld(c, writeRow);
                        }
                    }
                    writeRow++;
                }
            }

            return cleared;
        }

        // Recolors the cells of every full row white (the line-clear flash) and returns the count.
        // Does NOT remove anything — call ClearFullRows after the flash delay.
        public int FlashFullRows()
        {
            int count = 0;
            Vector4 white = new Vector4(1f, 1f, 1f, 1f);
            for (int row = 0; row < TotalRows; row++)
            {
                if (!IsRowFull(row))
                    continue;

                count++;
                for (int c = 0; c < Columns; c++)
                {
                    SpriteRendererComponent? sprite = m_Cells[c, row].GetComponent<SpriteRendererComponent>();
                    if (sprite != null)
                        sprite.Color = white;
                }
            }
            return count;
        }

        private bool IsRowFull(int row)
        {
            for (int c = 0; c < Columns; c++)
                if (m_Cells[c, row] == null)
                    return false;
            return true;
        }
    }
}
