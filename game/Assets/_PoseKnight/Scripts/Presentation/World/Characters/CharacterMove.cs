namespace PoseKnight.Presentation.World.Characters
{
    /// <summary>What a figure can do. An animator has a state with the same name for every move that its figure makes.</summary>
    public enum CharacterMove
    {
        Idle,
        Run,
        Slash,
        Block,
        Shoot,
        Hurt,
        Die,
        Victory
    }
}
