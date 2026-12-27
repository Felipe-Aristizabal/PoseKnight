namespace PoseKnight.Application.Recognition
{
    /// <summary>
    /// The upper body as every pose model, every recogniser and the study agree on it.
    /// Left and right are the player's own.
    /// </summary>
    public enum BodyJoint
    {
        Nose = 0,
        LeftShoulder = 1,
        RightShoulder = 2,
        LeftElbow = 3,
        RightElbow = 4,
        LeftWrist = 5,
        RightWrist = 6
    }
}
