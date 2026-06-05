using Timefall;

namespace Tetris
{
    // A reusable bundle of 4 sprite cells for non-interactive displays (ghost, hold, next-queue).
    // Created once; Set() repositions/recolors and shows them, Hide() collapses them out of view.
    // Cells are roots sitting just behind the active piece, so they never affect collision.
    public class CellGroup
    {
        private const float CellScale = 0.92f;
        private const float Z = -0.05f; // behind the active piece (z=0), in front of the well (z=-0.1)

        private readonly Entity[] m_Cells = new Entity[4];
        private readonly SpriteRendererComponent[] m_Sprites = new SpriteRendererComponent[4];

        public CellGroup(string name)
        {
            for (int i = 0; i < 4; i++)
            {
                Entity cell = Entity.Create(name);
                m_Sprites[i] = cell.AddComponent<SpriteRendererComponent>();
                m_Cells[i] = cell;
            }
            Hide();
        }

        // Place the 4 cells at the given world (x, y) positions with the given color, and show them.
        public void Set((float x, float y)[] positions, Vector4 color)
        {
            for (int i = 0; i < 4; i++)
            {
                m_Cells[i].LocalTranslation = new Vector3(positions[i].x, positions[i].y, Z);
                m_Cells[i].LocalScale = new Vector3(CellScale, CellScale, 1f);
                m_Sprites[i].Color = color;
            }
        }

        // Collapse to invisible (degenerate scale) without destroying the entities.
        public void Hide()
        {
            for (int i = 0; i < 4; i++)
                m_Cells[i].LocalScale = Vector3.Zero;
        }
    }
}
