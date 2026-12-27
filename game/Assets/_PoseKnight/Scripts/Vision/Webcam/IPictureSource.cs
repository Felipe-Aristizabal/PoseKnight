using UnityEngine;

namespace PoseKnight.Vision.Webcam
{
    /// <summary>Delivers pictures of the player.</summary>
    public interface IPictureSource
    {
        /// <summary>True in the frame in which a new picture arrived.</summary>
        bool HasNewPicture { get; }

        Texture Picture { get; }

        bool IsUpsideDown { get; }
    }
}
