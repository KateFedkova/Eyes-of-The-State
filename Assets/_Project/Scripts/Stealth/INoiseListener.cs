namespace EyesOfTheState.Stealth
{
    /// <summary>Something that can hear noises (a guard's HearingSensor). <see cref="NoiseEmitter"/> calls it for
    /// every noise whose radius reaches the listener's collider.</summary>
    public interface INoiseListener
    {
        void HearNoise(NoiseEvent noise);
    }
}
