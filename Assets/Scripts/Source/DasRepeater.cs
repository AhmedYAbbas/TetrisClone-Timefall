namespace Tetris
{
    // Horizontal auto-repeat (DAS/ARR) for a single held direction. Feed it the currently-held
    // direction each frame (-1 left, 0 none, +1 right) and the delta time; it returns how many
    // shift steps to apply this frame: 1 on the initial press, 0 while charging DAS, then a burst
    // at the ARR rate while held. ARR must be > 0.
    public class DasRepeater
    {
        private const float Das = 0.28f; // delay before auto-repeat begins
        private const float Arr = 0.11f; // interval between auto-repeats

        private int m_Dir;        // direction currently being charged (-1/0/+1)
        private float m_Timer;
        private bool m_Repeating;

        public int Update(int dir, float ts)
        {
            // No direction held: reset everything.
            if (dir == 0)
            {
                m_Dir = 0;
                m_Timer = 0f;
                m_Repeating = false;
                return 0;
            }

            // Fresh press (or direction switched): move once now, then start charging DAS.
            if (dir != m_Dir)
            {
                m_Dir = dir;
                m_Timer = 0f;
                m_Repeating = false;
                return 1;
            }

            // Same direction held: charge DAS, then emit ARR-paced steps.
            m_Timer += ts;

            if (!m_Repeating)
            {
                if (m_Timer < Das)
                    return 0;
                m_Repeating = true;
                m_Timer -= Das;
            }

            int steps = 0;
            while (m_Timer >= Arr)
            {
                m_Timer -= Arr;
                steps++;
            }
            return steps;
        }
    }
}
