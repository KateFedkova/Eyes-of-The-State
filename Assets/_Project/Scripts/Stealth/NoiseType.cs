namespace EyesOfTheState.Stealth
{
    /// <summary>What made a noise. Guards may react differently per type (violin = investigate, not chase).
    /// Emitting noise arrives in Task 12; boxes already expose an impact hook for <see cref="ObjectImpact"/>.</summary>
    public enum NoiseType
    {
        Footstep,
        Landing,
        ObjectImpact,
        Violin,
        Mechanism
    }
}
