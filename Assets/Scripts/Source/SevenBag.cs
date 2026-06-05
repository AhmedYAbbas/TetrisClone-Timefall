namespace Tetris
{
    // Fair randomizer: emits each of the 7 piece types once per "bag" of 7, refilling and
    // reshuffling when empty. The standard modern-Tetris randomizer.
    public class SevenBag
    {
        private static readonly PieceType[] s_All = { PieceType.I, PieceType.O, PieceType.T, PieceType.S, PieceType.Z, PieceType.J, PieceType.L };

        private readonly Random m_Random = new();
        private readonly List<PieceType> m_Bag = new();

        public PieceType Next()
        {
            if (m_Bag.Count == 0)
                Refill();

            int last = m_Bag.Count - 1;
            PieceType type = m_Bag[last];
            m_Bag.RemoveAt(last);
            return type;
        }

        private void Refill()
        {
            m_Bag.AddRange(s_All);
            // Fisher-Yates shuffle.
            for (int i = m_Bag.Count - 1; i > 0; i--)
            {
                int j = m_Random.Next(i + 1);
                (m_Bag[i], m_Bag[j]) = (m_Bag[j], m_Bag[i]);
            }
        }
    }
}
