using PoseKnight.Application.Ports;

namespace PoseKnight.Vision.Webcam
{
    /// <summary>A camera that looks at the player: it can be switched on and off, and it delivers pictures.</summary>
    public interface IPlayerCamera : ICameraSwitch, IPictureSource
    {
        /// <summary>Call once per frame, before anybody asks for a picture.</summary>
        void Tick(float deltaSeconds);
    }
}
