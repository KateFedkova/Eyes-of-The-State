namespace EyesOfTheState.Stealth
{
    /// <summary>What made a noise (see <see cref="NoiseEvent"/>). For now every type makes a guard investigate, never
    /// chase. Emitted by PlayerNoise (Footstep, Landing) and ImpactNoise (ObjectImpact); Violin and Mechanism come
    /// in later tasks.</summary>
    public enum NoiseType
    {
        Footstep,
        Landing,
        ObjectImpact,
        Violin,
        Mechanism
    }
}
