using Timefall;

namespace Sandbox
{
    public class Player : Entity
    {
        private TransformComponent m_Transform;
        private Rigidbody2DComponent m_Rigidbody;
        private TextComponent m_Text;

        public float Speed = 40f;
        public float Time;
        public override void OnCreate()
        {
            Console.WriteLine($"Sandbox.Player OnCreate called! - {ID}");

            m_Transform = GetComponent<TransformComponent>();
            m_Rigidbody = GetComponent<Rigidbody2DComponent>();
            m_Text = GetComponent<TextComponent>();

            Console.WriteLine($"Initial Text: {m_Text.Text}");
            m_Text.Text = "Hello, Timefall!";
            Console.WriteLine($"Updated Text: {m_Text.Text}");

            Console.WriteLine($"Initial Text Color: {m_Text.Color}");
            m_Text.Color = new Vector4(1f, 0f, 0f, 1f); // Red color
            Console.WriteLine($"Updated Text Color: {m_Text.Color}");

            Console.WriteLine($"Initial Text Kerning: {m_Text.Kerning}");
            m_Text.Kerning = 2f; // Increase kerning
            Console.WriteLine($"Updated Text Kerning: {m_Text.Kerning}");

            Console.WriteLine($"Initial Text Line Spacing: {m_Text.LineSpacing}");
            m_Text.LineSpacing = 3f; // Increase line spacing
            Console.WriteLine($"Updated Text Line Spacing: {m_Text.LineSpacing}");
        }

        public override void OnUpdate(float ts)
        {
            //Console.WriteLine($"Sandbox.Player OnUpdate called with timestep: {ts}");
            Time += ts;

            Vector3 velocity = Vector3.Zero;

            if (Input.IsKeyDown(KeyCode.W))
                velocity.Y += 1f;
            else if (Input.IsKeyDown(KeyCode.S))
                velocity.Y -= 1f;

            if (Input.IsKeyDown(KeyCode.A))
                velocity.X -= 1f;
            else if (Input.IsKeyDown(KeyCode.D))
                velocity.X += 1f;

            Entity cameraEntity = FindEntityByName("Camera");
            if (cameraEntity != null)
            {
                Camera camera = cameraEntity.As<Camera>();
                if (camera == null)
                    return;

                if (Input.IsKeyDown(KeyCode.Q))
                    camera.DistanceFromPlayer += Speed * 2.0f * ts;
                else if (Input.IsKeyDown(KeyCode.E))
                    camera.DistanceFromPlayer -= Speed * 2.0f * ts;
            }

            velocity *= Speed * ts;

            m_Rigidbody.ApplyLinearImpulse(velocity.XY, true);

            //Vector3 translation = m_Transform.Translation;
            //translation += velocity * ts;
            //m_Transform.Translation = translation;
        }
    }
}
