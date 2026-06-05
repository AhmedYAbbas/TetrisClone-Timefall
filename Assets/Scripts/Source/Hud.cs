using Timefall;

namespace Tetris
{
    // Owns the non-interactive piece displays (ghost, hold, next-queue) and the text HUD (score,
    // level, lines, game-over, paused). Each cell display is a CellGroup; each readout is a runtime
    // TextComponent (default font). Constructed in GameManager.OnCreate so the scene context exists.
    public class Hud
    {
        private const float GhostAlpha = 0.25f;
        private const float HoldX = -5f, HoldY = 17f;
        private const float NextX = 12f, NextY = 18f, NextSpacing = 3f;

        private readonly CellGroup m_Ghost = new("Ghost");
        private readonly CellGroup m_Hold = new("Hold");
        private readonly CellGroup[] m_Next;

        private readonly TextComponent m_Score;
        private readonly TextComponent m_Level;
        private readonly TextComponent m_Lines;
        private readonly TextComponent m_GameOver;
        private readonly TextComponent m_Paused;

        public Hud(int previewCount)
        {
            m_Next = new CellGroup[previewCount];
            for (int i = 0; i < previewCount; i++)
                m_Next[i] = new CellGroup($"Next{i}");

            m_Score = MakeText("ScoreText", new Vector3(-7.5f, 13f, 0f), 1.0f);
            m_Level = MakeText("LevelText", new Vector3(-7.5f, 11f, 0f), 1.0f);
            m_Lines = MakeText("LinesText", new Vector3(-7.5f, 9f, 0f), 1.0f);
            m_GameOver = MakeText("GameOverText", new Vector3(-2.5f, 11f, 0.2f), 1.0f);
            m_Paused = MakeText("PausedText", new Vector3(3.6f, 10f, 0.2f), 1.0f);
        }

        public void ShowStats(int score, int level, int lines)
        {
            m_Score.Text = $"Score: {score}";
            m_Level.Text = $"Level: {level}";
            m_Lines.Text = $"Lines: {lines}";
        }

        public void ShowGameOver(int score) => m_GameOver.Text = $"GAME OVER - Score {score} - R to restart";

        public void ShowPaused(bool paused) => m_Paused.Text = paused ? "PAUSED" : "";

        // Translucent landing preview that tracks the active piece — call every frame.
        public void UpdateGhost(ActivePiece? piece, Board board)
        {
            if (piece == null)
            {
                m_Ghost.Hide();
                return;
            }

            (int col, int row)[] cells = piece.GhostCells(board);
            var positions = new (float x, float y)[4];
            for (int i = 0; i < 4; i++)
            {
                Vector3 w = board.CellToWorld(cells[i].col, cells[i].row);
                positions[i] = (w.X, w.Y);
            }

            Vector4 color = Tetromino.Color(piece.Type);
            color.W = GhostAlpha;
            m_Ghost.Set(positions, color);
        }

        public void ShowHold(PieceType? type)
        {
            if (type == null)
                m_Hold.Hide();
            else
                RenderPiece(m_Hold, type.Value, HoldX, HoldY);
        }

        public void ShowNext(IEnumerable<PieceType> queue)
        {
            int i = 0;
            foreach (PieceType type in queue)
            {
                if (i >= m_Next.Length)
                    break;
                RenderPiece(m_Next[i], type, NextX, NextY - i * NextSpacing);
                i++;
            }
        }

        // Draw a piece centered on a panel origin, so every shape (O, I, ...) sits consistently
        // regardless of where its cells fall within its bounding box.
        private static void RenderPiece(CellGroup group, PieceType type, float originX, float originY)
        {
            (int x, int y)[] offsets = Tetromino.SpawnOffsets(type);

            int minX = offsets[0].x, maxX = offsets[0].x, minY = offsets[0].y, maxY = offsets[0].y;
            foreach (var (x, y) in offsets)
            {
                minX = Math.Min(minX, x);
                maxX = Math.Max(maxX, x);
                minY = Math.Min(minY, y);
                maxY = Math.Max(maxY, y);
            }
            float cx = (minX + maxX) * 0.5f; // bounding-box center to subtract
            float cy = (minY + maxY) * 0.5f;

            var positions = new (float x, float y)[4];
            for (int i = 0; i < 4; i++)
                positions[i] = (originX + offsets[i].x - cx, originY + offsets[i].y - cy);
            group.Set(positions, Tetromino.Color(type));
        }

        private static TextComponent MakeText(string name, Vector3 pos, float scale)
        {
            Entity e = Entity.Create(name);
            e.LocalTranslation = pos;
            e.LocalScale = new Vector3(scale, scale, scale);
            return e.AddComponent<TextComponent>();
        }
    }
}
