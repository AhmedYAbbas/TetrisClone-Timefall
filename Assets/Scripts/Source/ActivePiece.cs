using Timefall;

namespace Tetris
{
    // The falling piece: a parent entity plus 4 child cell entities. Movement translates the parent;
    // rotation re-lays the children to the new state's offsets (instant). Collision and SRS kicks are
    // exact integer checks against the Board grid. On lock, cells reparent to the Board node, get a
    // BlockTag, and are recorded in the grid; the parent is destroyed.
    public class ActivePiece
    {
        private readonly Entity m_Parent;
        private readonly Entity[] m_Cells;
        private readonly PieceType m_Type;
        private int m_Rotation;
        private int m_AnchorCol;
        private int m_AnchorRow;

        public PieceType Type => m_Type;

        public ActivePiece(Board board, PieceType type, int anchorCol, int anchorRow)
        {
            m_Type = type;
            m_Rotation = 0;
            m_AnchorCol = anchorCol;
            m_AnchorRow = anchorRow;

            Vector4 color = Tetromino.Color(type);
            (int x, int y)[] offsets = Tetromino.RotatedOffsets(type, 0);

            m_Parent = Entity.Create($"Piece ({type})");
            m_Parent.LocalTranslation = board.CellToWorld(anchorCol, anchorRow);

            m_Cells = new Entity[4];
            for (int i = 0; i < 4; i++)
            {
                var (x, y) = offsets[i];
                Entity cell = Entity.Create($"Cell {i}");
                cell.Parent = m_Parent;
                cell.LocalTranslation = new Vector3(x, y, 0f);
                cell.LocalScale = new Vector3(0.92f, 0.92f, 1f);
                cell.AddComponent<SpriteRendererComponent>().Color = color;
                m_Cells[i] = cell;
            }
        }

        public IEnumerable<(int col, int row)> Cells()
            => Tetromino.CellsAt(m_Type, m_Rotation, m_AnchorCol, m_AnchorRow);

        // The absolute cells this piece would occupy if hard-dropped from its current position.
        public (int col, int row)[] GhostCells(Board board)
        {
            int dropRow = m_AnchorRow;
            while (board.CanPlace(Tetromino.CellsAt(m_Type, m_Rotation, m_AnchorCol, dropRow - 1)))
                dropRow--;

            (int x, int y)[] offsets = Tetromino.RotatedOffsets(m_Type, m_Rotation);
            var cells = new (int col, int row)[4];
            for (int i = 0; i < 4; i++)
                cells[i] = (m_AnchorCol + offsets[i].x, dropRow + offsets[i].y);
            return cells;
        }

        public bool IsGrounded(Board board)
            => !board.CanPlace(Tetromino.CellsAt(m_Type, m_Rotation, m_AnchorCol, m_AnchorRow - 1));

        public bool TryMove(int dCol, int dRow, Board board)
        {
            int nc = m_AnchorCol + dCol;
            int nr = m_AnchorRow + dRow;
            if (!board.CanPlace(Tetromino.CellsAt(m_Type, m_Rotation, nc, nr)))
                return false;

            m_AnchorCol = nc;
            m_AnchorRow = nr;
            m_Parent.LocalTranslation = board.CellToWorld(nc, nr);
            return true;
        }

        // Rotate (dir +1 CW, -1 CCW) with SRS wall kicks. Tries each kick in order; the first whose
        // rotated cells fit wins (applying that kick to the anchor). Returns false if all kicks fail.
        public bool TryRotate(int dir, Board board)
        {
            int newRot = (m_Rotation + dir + 4) % 4;
            foreach (var (kx, ky) in SrsKicks.Get(m_Type, m_Rotation, newRot))
            {
                int nc = m_AnchorCol + kx;
                int nr = m_AnchorRow + ky;
                if (board.CanPlace(Tetromino.CellsAt(m_Type, newRot, nc, nr)))
                {
                    m_Rotation = newRot;
                    m_AnchorCol = nc;
                    m_AnchorRow = nr;
                    m_Parent.LocalTranslation = board.CellToWorld(nc, nr);
                    ApplyOffsets(Tetromino.RotatedOffsets(m_Type, newRot));
                    return true;
                }
            }
            return false;
        }

        // Re-lay the 4 child cells to the given local offsets (the rotation visual).
        private void ApplyOffsets((int x, int y)[] offsets)
        {
            for (int i = 0; i < 4; i++)
                m_Cells[i].LocalTranslation = new Vector3(offsets[i].x, offsets[i].y, 0f);
        }

        public void Lock(Board board, Entity boardNode)
        {
            (int x, int y)[] offsets = Tetromino.RotatedOffsets(m_Type, m_Rotation);
            for (int i = 0; i < m_Cells.Length; i++)
            {
                int col = m_AnchorCol + offsets[i].x;
                int row = m_AnchorRow + offsets[i].y;

                Entity cell = m_Cells[i];
                cell.Parent = boardNode;       // preserves world position
                cell.AddComponent<BlockTag>();
                board.SetCell(col, row, cell);
            }

            m_Parent.Destroy();
        }

        // Removes this (un-locked) piece from the scene — used by hold-swap.
        public void Destroy() => m_Parent.Destroy();
    }
}
