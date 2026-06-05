using Timefall;

namespace Tetris
{
    // The single scripted entity in the Game scene. Owns the gameplay systems and drives the loop.
    // 8.3: adds rotation (Up/X = CW, Z = CCW) with SRS wall kicks, on top of 8.2's movement, drops,
    // and lock delay. A successful rotate while grounded resets the lock timer (within the cap).
    public class GameManager : Entity
    {
        private const int SpawnRow = 18;              // box bottom-left row at spawn (tunable)
        private const float GravityInterval = 0.8f;
        private const float SoftDropInterval = 0.12f;
        private const float LockDelay = 0.5f;
        private const int MaxLockResets = 15;

        private Board m_Board = null!;
        private SevenBag m_Bag = null!;
        private Entity m_BoardNode = null!;
        private ActivePiece? m_Piece;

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

            SpawnNextPiece();
        }

        public override void OnUpdate(float ts)
        {
            if (m_GameOver || m_Piece == null)
                return;

            // 1. Hard drop: straight down until blocked, then lock immediately.
            if (Input.IsKeyPressedThisFrame(KeyCode.Space))
            {
                while (m_Piece.TryMove(0, -1, m_Board)) { }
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

            // 4. Gravity (soft drop shortens the interval).
            bool softDrop = Input.IsKeyDown(KeyCode.Down) || Input.IsKeyDown(KeyCode.S);
            if (Input.IsKeyPressedThisFrame(KeyCode.Down) || Input.IsKeyPressedThisFrame(KeyCode.S))
                m_GravityTimer = SoftDropInterval; // start soft-drop cadence fresh (no carried-over burst)

            float interval = softDrop ? SoftDropInterval : GravityInterval;
            m_GravityTimer += ts;
            bool steppedDown = false;
            if (m_GravityTimer >= interval)
            {
                m_GravityTimer -= interval;
                steppedDown = m_Piece.TryMove(0, -1, m_Board);
            }

            // 5. Lock delay.
            if (!m_Piece.IsGrounded(m_Board))
            {
                m_LockTimer = 0f;
                m_LockResets = 0;
            }
            else
            {
                // A move OR rotate (that wasn't a downward step) resets the timer, up to the cap.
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
        }

        // -1 (left), +1 (right), or 0 when neither or both are held.
        private static int ReadHorizontalDir()
        {
            bool left = Input.IsKeyDown(KeyCode.Left) || Input.IsKeyDown(KeyCode.A);
            bool right = Input.IsKeyDown(KeyCode.Right) || Input.IsKeyDown(KeyCode.D);
            return (right ? 1 : 0) - (left ? 1 : 0);
        }

        private void LockAndSpawn()
        {
            m_Piece!.Lock(m_Board, m_BoardNode);
            m_GravityTimer = 0f;
            m_LockTimer = 0f;
            m_LockResets = 0;
            SpawnNextPiece();
        }

        private void SpawnNextPiece()
        {
            PieceType type = m_Bag.Next();
            int spawnCol = (Board.Columns - Tetromino.BoxSize(type)) / 2;

            if (!m_Board.CanPlace(Tetromino.CellsAt(type, 0, spawnCol, SpawnRow)))
            {
                m_GameOver = true;
                m_Piece = null;
                Console.WriteLine("GAME OVER - spawn blocked.");
                return;
            }

            m_Piece = new ActivePiece(m_Board, type, spawnCol, SpawnRow);
        }

        private void SpawnWellBackdrop()
        {
            Entity well = Entity.Create("Well");
            well.LocalTranslation = new Vector3(m_Board.Center.X, m_Board.Center.Y, -0.1f);
            well.LocalScale = new Vector3(Board.Columns, Board.Rows, 1f);
            well.AddComponent<SpriteRendererComponent>().Color = new Vector4(0.08f, 0.08f, 0.10f, 1f);
        }
    }
}
