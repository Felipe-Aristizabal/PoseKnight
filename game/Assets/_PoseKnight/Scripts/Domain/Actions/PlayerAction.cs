namespace PoseKnight.Domain.Actions
{
    /// <summary>The body movements the game understands, in the order shared with the network outputs.</summary>
    public enum PlayerAction
    {
        Idle = 0,
        Slash = 1,
        Block = 2,
        Shoot = 3
    }
}
