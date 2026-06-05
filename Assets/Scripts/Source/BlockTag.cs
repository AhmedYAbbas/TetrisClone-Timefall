using Timefall;

namespace Tetris
{
    // Identity tag for a cell that has locked into the board. Empty for now — collision uses the
    // Board grid (Option B); BlockTag marks the visual cell entities for later row operations (8.4).
    // Native-backed user component (Phase 3): TypeRegistry registers even a property-less Component.
    public class BlockTag : Component { }
}
