namespace Tetris
{
    // Tracks score, lines cleared, level, and the level-based gravity speed.
    public class Scorer
    {
        // Points per simultaneous line clear (index = line count), multiplied by the current level.
        private static readonly int[] s_LineScores = { 0, 100, 300, 500, 800 };

        public int Score { get; private set; }
        public int Lines { get; private set; }
        public int Level => 1 + Lines / 10;

        public void AddLineClears(int count)
        {
            if (count <= 0)
                return;
            if (count > 4)
                count = 4;
            Score += s_LineScores[count] * Level; // scored at the level before these lines are counted
            Lines += count;
        }

        public void AddSoftDrop(int cells) => Score += cells;     // 1 point per soft-dropped cell
        public void AddHardDrop(int cells) => Score += cells * 2; // 2 points per hard-dropped cell

        // Seconds per gravity step, decreasing with level. Geometric curve from the base feel (0.8s
        // at level 1), floored so it never reaches zero. Tunable.
        public float GravityInterval => MathF.Max(0.8f * MathF.Pow(0.85f, Level - 1), 0.05f);
    }
}
