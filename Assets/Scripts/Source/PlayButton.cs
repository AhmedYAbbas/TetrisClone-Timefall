using Timefall;
using Timefall.UI;

namespace Tetris
{
    // Concrete menu button: loads the Game scene when clicked. Attach to an entity that has a
    // SpriteRendererComponent quad (the Button base hit-tests its world-space AABB); an optional
    // child entity holds the "Play" TextComponent label.
    public class PlayButton : Button
    {
        protected override void OnClick() => SceneManager.LoadScene("Game");
    }
}
