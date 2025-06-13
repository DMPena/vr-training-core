namespace VRTraining.Core.Interfaces
{
    public interface ITrainingModeProvider
    {
        ModuleType CurrentMode { get; }

        bool ShowHints { get; }
        bool AllowRetry { get; }
        bool ProvideImmediateFeedback { get; }

        void SwitchMode(ModuleType newMode);
    }
}
