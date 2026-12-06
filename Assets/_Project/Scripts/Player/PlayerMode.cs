namespace EyesOfTheState.Player
{
    /// <summary>What Karl is currently doing. <see cref="PlayerController"/> decides what each mode allows.</summary>
    public enum PlayerMode
    {
        Normal,
        Pushing,
        Hiding,
        PlayingViolin,
        Crawling,
        Disabled
    }
}
