using System;
using UnityEngine;
using System.Collections;
using VRTraining.Core.Interfaces;

public abstract class AbstractTask : MonoBehaviour, ITask
{
   public abstract string TaskID { get; }
    public abstract string TaskName { get; }
    public abstract string Description { get; }
    public abstract bool IsOptional { get; }

    public bool IsCompleted { get; protected set; }

    public event System.Action OnTaskCompleted;
    public event System.Action OnTaskFailed;

    public virtual void StartTask() { }
    public virtual void CompleteTask()
    {
        // IsCompleted = true;
        // Debug.Log($"[Task] {TaskName} completed!");
        OnTaskCompleted?.Invoke();
    }
    public virtual void ResetTask()
    {
        IsCompleted = false;
        Debug.Log($"[Task] {TaskName} reset.");
    }
    public abstract string GetHint();
    public virtual void FailTask()
    {
        OnTaskFailed?.Invoke();
        Debug.LogWarning($"[Task] {TaskName} failed.");
    }

    protected Highlightable highlightTarget;


    [Header("Visual Cue Settings")]
    [SerializeField] protected ParticleSystem visualCue;
    [SerializeField] protected Transform visualCueTargetTransform; // Where to place the cue
    [SerializeField] protected Vector3 visualCueOffset = Vector3.zero;
    [SerializeField] protected float visualCueStartSize = 1f;

    [Header("Feedback Messages")]
    [SerializeField] protected string successMessage = "Task completed successfully!";
    [SerializeField] protected string failMessage = "Task failed.";

    [Header("Hint Settings")]
    // Default delay (seconds) before showing training-mode hint; tasks can override if needed
    [SerializeField] protected float hintDelay = 15f;

    protected virtual void SetHighlightTarget(GameObject target)
    {
        highlightTarget = target ? target.GetComponent<Highlightable>() : null;
        if (highlightTarget == null && target != null)
        {
            highlightTarget = target.GetComponentInChildren<Highlightable>(true);
        }
    }

    protected void SetHighlight(bool value, bool useOutlineOnly)
    {
        if (highlightTarget != null)
        {
            highlightTarget.Highlight(value, true); // Enable pulse if needed
            highlightTarget.SetUseOutlineOnly(useOutlineOnly);
        }
    }
    [SerializeField] protected MonoBehaviour modeProviderSource;
    protected ITrainingModeProvider modeProvider;

    protected virtual void Awake()
    {
        if (modeProviderSource != null)
            modeProvider = modeProviderSource as ITrainingModeProvider;
    }

    protected bool IsTrainingMode => modeProvider != null && modeProvider.CurrentMode == ModuleType.Training;

    public void SetModeProvider(MonoBehaviour providerSource, ITrainingModeProvider provider)
    {
        modeProviderSource = providerSource;
        modeProvider = provider;
    }

    protected IEnumerator CompleteAfterFeedback(
    IFeedback feedbackManager,
    string message,
    float duration,
    bool isSuccess)
    {
        Coroutine feedbackRoutine = isSuccess
            ? feedbackManager.ShowSuccessFeedback(message, duration)
            : feedbackManager.ShowErrorFeedback(message, duration);

        if (feedbackRoutine != null)
            yield return feedbackRoutine;

        if (isSuccess)
            FinalizeTaskCompletion();
        else
            FinalizeTaskFailure();
    }

    protected void FinalizeTaskCompletion()
    {
        if (!IsCompleted)
        {
            IsCompleted = true;
            OnTaskCompleted?.Invoke();
        }
    }
    
    protected void FinalizeTaskFailure()
    {
        if (!IsCompleted)
        {
            IsCompleted = true;
            // Place any failure-specific logic here (e.g., logging, analytics, events)
            // Optionally, you could add an OnTaskFailed event if needed
            OnTaskFailed?.Invoke();
            Debug.LogWarning($"[Task] {TaskName} finalized as failed.");
        }
    }

    protected void ShowVisualCue(Transform target = null, Vector3? offset = null, float? startSize = null)
    {
        if (visualCue != null)
        {
            // Set position
            Transform cueTarget = target ?? visualCueTargetTransform;
            Vector3 cueOffset = offset ?? visualCueOffset;
            if (cueTarget != null)
                visualCue.transform.position = cueTarget.position + cueOffset;

            // Set start size
            var main = visualCue.main;
            main.startSize = startSize ?? visualCueStartSize;

            if (!visualCue.isPlaying)
                visualCue.Play();
        }
    }

    protected void HideVisualCue()
    {
        if (visualCue != null && visualCue.isPlaying)
            visualCue.Stop();
    }

    // ------------------------
    // Hint timer helpers (shared by tasks)
    // Start a delayed hint coroutine that runs `showAction` after `delay` seconds.
    // Returns the running Coroutine so caller can cancel it later.
    protected Coroutine StartHintTimer(float delay, Action showAction)
    {
        return StartCoroutine(HintTimerCoroutine(delay, showAction));
    }

    // Cancel a running hint coroutine by reference (sets the ref to null)
    protected void CancelHintTimer(ref Coroutine hintCoroutine)
    {
        if (hintCoroutine != null)
        {
            try { StopCoroutine(hintCoroutine); } catch { }
            hintCoroutine = null;
        }
    }

    private IEnumerator HintTimerCoroutine(float delay, Action showAction)
    {
        yield return new WaitForSeconds(delay);
        showAction?.Invoke();
    }
}
