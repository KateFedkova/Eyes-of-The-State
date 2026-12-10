namespace EyesOfTheState.Interaction
{
    /// <summary>
    /// Anything Karl can use with the Interact button (levers, panels, hiding spots, boxes). The implementing
    /// component must sit on, or above, a trigger collider on the Interactable layer so
    /// <see cref="PlayerInteractor"/> can find it.
    /// </summary>
    public interface IInteractable
    {
        /// <summary>Verb shown in the prompt, e.g. "Pull" → "[E] Pull".</summary>
        string PromptText { get; }

        /// <summary>False hides the prompt and ignores the button (e.g. a lever that is jammed).</summary>
        bool CanInteract(PlayerInteractor interactor);

        void Interact(PlayerInteractor interactor);
    }
}
