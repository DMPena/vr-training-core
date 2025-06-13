namespace VRTraining.Core.Interfaces
{
    public interface IFeedback
    {
        void ShowSuccessFeedback(string message = null);
        void ShowErrorFeedback(string message = null);
        void ShowHint(string hint);
        void ClearFeedback();
    }
}
