using Timefall;

namespace Tetris
{
    // The single scripted entity in the Game scene. Owns the gameplay systems and drives the loop.
    // 8.6: scoring (line clears + drops), level-based gravity speed, a text HUD, and a game-over
    // state with restart (R / Enter). Completes the playable game.
    public class GameManager : Entity
    {
        private const int SpawnRow = 18;
        private const int PreviewCount = 5;
        private const float SoftDropInterval = 0.12f;
        private const float LockDelay = 0.5f;
        private const int MaxLockResets = 15;

        private Board m_Board = null!;
        private SevenBag m_Bag = null!;
        private Entity m_BoardNode = null!;
        private Hud m_Hud = null!;
        private ActivePiece? m_Piece;

        private readonly Scorer m_Scorer = new();
        private readonly Queue<PieceType> m_Next = new();
        private PieceType? m_HoldType;
        private bool m_HoldUsed;

        private readonly DasRepeater m_Das = new();
        private float m_GravityTimer;
        private float m_LockTimer;
        private int m_LockResets;
        private bool m_GameOver;

        public override void OnCreate()
        {
            m_Board = new Board();
            m_Bag = new SevenBag();

            SpawnWellBackdrop();
            m_BoardNode = Entity.Create("Board");

            // Hud after the well so its cells render on top of it (creation-order draw).
            m_Hud = new Hud(PreviewCount);

            for (int i = 0; i < PreviewCount; i++)
                m_Next.Enqueue(m_Bag.Next());

            m_Hud.ShowHold(m_HoldType);
            UpdateStats();
            SpawnNextPiece();
        }

        public override void OnUpdate(float ts)
        {
            if (m_GameOver)
            {
                if (Input.IsKeyPressedThisFrame(KeyCode.R) || Input.IsKeyPressedThisFrame(KeyCode.Enter))
                    SceneManager.LoadScene("Game");
                return;
            }

            if (m_Piece == null)
                return;

            // Hold (C / Left-Shift) — once per piece.
            if (!m_HoldUsed && (Input.IsKeyPressedThisFrame(KeyCode.C) || Input.IsKeyPressedThisFrame(KeyCode.LeftShift)))
            {
                Hold();
                return;
            }

            // 1. Hard drop (scores 2 per cell).
            if (Input.IsKeyPressedThisFrame(KeyCode.Space))
            {
                int dist = 0;
                while (m_Piece.TryMove(0, -1, m_Board))
                    dist++;
                m_Scorer.AddHardDrop(dist);
                LockAndSpawn();
                return;
            }

            // 2. Rotation (CW: Up/X, CCW: Z).
            bool rotated = false;
            if (Input.IsKeyPressedThisFrame(KeyCode.Up) || Input.IsKeyPressedThisFrame(KeyCode.X))
                rotated = m_Piece.TryRotate(1, m_Board);
            else if (Input.IsKeyPressedThisFrame(KeyCode.Z))
                rotated = m_Piece.TryRotate(-1, m_Board);

            // 3. Horizontal movement (DAS/ARR).
            int dir = ReadHorizontalDir();
            int steps = m_Das.Update(dir, ts);
            bool movedHorizontally = false;
            for (int i = 0; i < steps; i++)
            {
                if (!m_Piece.TryMove(dir, 0, m_Board))
                    break;
                movedHorizontally = true;
            }

            // 4. Gravity (soft drop shortens the interval and scores 1 per cell; speed scales with level).
            bool softDrop = Input.IsKeyDown(KeyCode.Down) || Input.IsKeyDown(KeyCode.S);
            if (Input.IsKeyPressedThisFrame(KeyCode.Down) || Input.IsKeyPressedThisFrame(KeyCode.S))
                m_GravityTimer = SoftDropInterval; // start soft-drop cadence fresh (no carried-over burst)

            float interval = softDrop ? SoftDropInterval : m_Scorer.GravityInterval;
            m_GravityTimer += ts;
            bool steppedDown = false;
            if (m_GravityTimer >= interval)
            {
                m_GravityTimer -= interval;
                steppedDown = m_Piece.TryMove(0, -1, m_Board);
                if (steppedDown && softDrop)
                {
                    m_Scorer.AddSoftDrop(1);
                    UpdateStats();
                }
            }

            // 5. Lock delay.
            if (!m_Piece.IsGrounded(m_Board))
            {
                m_LockTimer = 0f;
                m_LockResets = 0;
            }
            else
            {
                if ((movedHorizontally || rotated) && !steppedDown && m_LockResets < MaxLockResets)
                {
                    m_LockTimer = 0f;
                    m_LockResets++;
                }

                m_LockTimer += ts;
                if (m_LockTimer >= LockDelay)
                {
                    LockAndSpawn();
                    return;
                }
            }

            m_Hud.UpdateGhost(m_Piece, m_Board);
        }

        // -1 (left), +1 (right), or 0 when neither or both are held.
        private static int ReadHorizontalDir()
        {
            bool left = Input.IsKeyDown(KeyCode.Left) || Input.IsKeyDown(KeyCode.A);
            bool right = Input.IsKeyDown(KeyCode.Right) || Input.IsKeyDown(KeyCode.D);
            return (right ? 1 : 0) - (left ? 1 : 0);
        }

        // Swap the active piece into hold (once per piece; the flag resets on lock).
        private void Hold()
        {
            PieceType current = m_Piece!.Type;
            m_Piece.Destroy();

            if (m_HoldType == null)
            {
                m_HoldType = current;
                SpawnNextPiece();
            }
            else
            {
                PieceType swapIn = m_HoldType.Value;
                m_HoldType = current;
                SpawnPiece(swapIn);
            }

            m_HoldUsed = true;
            m_GravityTimer = 0f;
            m_LockTimer = 0f;
            m_LockResets = 0;
            m_Hud.ShowHold(m_HoldType);
        }

        private void LockAndSpawn()
        {
            m_Piece!.Lock(m_Board, m_BoardNode);
            int cleared = m_Board.ClearFullRows();
            m_Scorer.AddLineClears(cleared);
            UpdateStats();

            m_GravityTimer = 0f;
            m_LockTimer = 0f;
            m_LockResets = 0;
            m_HoldUsed = false;
            SpawnNextPiece();
        }

        private void SpawnNextPiece()
        {
            PieceType type = m_Next.Dequeue();
            m_Next.Enqueue(m_Bag.Next());
            m_Hud.ShowNext(m_Next);
            SpawnPiece(type);
        }

        private void SpawnPiece(PieceType type)
        {
            int spawnCol = (Board.Columns - Tetromino.BoxSize(type)) / 2;

            if (!m_Board.CanPlace(Tetromino.CellsAt(type, 0, spawnCol, SpawnRow)))
            {
                m_GameOver = true;
                m_Piece = null;
                m_Hud.UpdateGhost(null, m_Board);
                m_Hud.ShowGameOver(m_Scorer.Score);
                Console.WriteLine($"GAME OVER - score {m_Scorer.Score}");
                return;
            }

            m_Piece = new ActivePiece(m_Board, type, spawnCol, SpawnRow);
            m_Hud.UpdateGhost(m_Piece, m_Board);
        }

        private void UpdateStats() => m_Hud.ShowStats(m_Scorer.Score, m_Scorer.Level, m_Scorer.Lines);

        private void SpawnWellBackdrop()
        {
            Entity well = Entity.Create("Well");
            well.LocalTranslation = new Vector3(m_Board.Center.X, m_Board.Center.Y, -0.1f);
            well.LocalScale = new Vector3(Board.Columns, Board.Rows, 1f);
            well.AddComponent<SpriteRendererComponent>().Color = new Vector4(0.08f, 0.08f, 0.10f, 1f);
        }
    }
}
