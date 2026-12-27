namespace PoseKnight.Application.Ports
{
    /// <summary>Both volumes run from 0 to 1.</summary>
    public interface IVolumeControl
    {
        void SetMusic(float volume);

        void SetEffects(float volume);
    }
}
