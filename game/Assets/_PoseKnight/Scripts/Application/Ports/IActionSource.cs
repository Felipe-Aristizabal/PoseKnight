namespace PoseKnight.Application.Ports
{
    /// <summary>Lets the game be played by any controller.</summary>
    public interface IActionSource
    {
        /// <summary>Called once per tick.</summary>
        ActionReading Read();
    }
}
