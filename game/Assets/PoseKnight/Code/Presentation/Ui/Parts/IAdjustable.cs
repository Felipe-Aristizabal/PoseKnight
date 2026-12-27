namespace PoseKnight.Presentation.Ui.Parts
{
    /// <summary>A value that can be changed step by step, with the arrow keys or a gamepad.</summary>
    public interface IAdjustable
    {
        /// <param name="direction">-1 or 1.</param>
        void Step(int direction);
    }
}
