using UnityEngine;

namespace VRTraining.Core.Interfaces
{
    public interface IFeedback
    {
        Coroutine ShowSuccessFeedback(string message = null, float fadeDelay = 2f);
        Coroutine ShowErrorFeedback(string message = null, float fadeDelay = 2f);
        void ShowHint(string hint);
        void ClearFeedback();
    }
}
