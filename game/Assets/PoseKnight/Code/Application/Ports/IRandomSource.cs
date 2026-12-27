namespace PoseKnight.Application.Ports
{
    /// <summary>Supplies the chance in a run, replaceable so that runs can be repeated.</summary>
    public interface IRandomSource
    {
        /// <summary>A number from 0 (included) to 1 (excluded).</summary>
        float NextValue();
    }
}
