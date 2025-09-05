using UnityEngine;
using UnityEngine.UI;
using VRTraining.Core.Interfaces;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactors;
using System.Collections;
using UnityEngine.XR.Interaction.Toolkit.Inputs.Haptics;
using TMPro;



public class SimpleFeedbackManager : MonoBehaviour, IFeedback
{
    [Header("UI Feedback")]
    [SerializeField] private TextMeshProUGUI feedbackText;
    [SerializeField] private GameObject uiPanel;

    [Header("Audio Feedback")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip successClip;
    [SerializeField] private AudioClip errorClip;
    [SerializeField] private AudioClip hintClip;

    [Header("Haptic Feedback")]
    [SerializeField] private HapticImpulsePlayer impulsePlayer;
    //To do - target interactive controller left or right or both
    // [SerializeField] private float amplitude = 1.0f;
    // [SerializeField] private float duration = 0.3f;

    public void ShowHint(string hint)
    {

        if (impulsePlayer) TriggerHaptic(0.2f, 0.1f); // Light haptic
        // Debug.Log($"[HINT] {hint}");
        if (uiPanel) uiPanel.SetActive(true);
        SetFeedbackText(hint, Color.white);
        if (audioSource && hintClip) audioSource.PlayOneShot(hintClip);
    }

    public Coroutine ShowSuccessFeedback(string message, float fadeDelay = 2f)
    {
        if (impulsePlayer) TriggerHaptic(0.5f, 0.2f); // Softer haptic
        if (uiPanel) uiPanel.SetActive(true);
        SetFeedbackText(message, Color.green);
        if (audioSource && successClip) audioSource.PlayOneShot(successClip);
        return StartCoroutine(FadeOutText(fadeDelay));
    }

    private void SetFeedbackText(string textMessage, Color color)
    {
        if (feedbackText)
        {
            feedbackText.text = textMessage;
            feedbackText.color = color;
        }
    }

    private IEnumerator FadeOutText(float delay)
    {
        yield return new WaitForSeconds(delay);
        if (feedbackText)
        {
            feedbackText.text = "";
            feedbackText.color = Color.white;
        }
        if (uiPanel) uiPanel.SetActive(false);
    }

    public Coroutine ShowErrorFeedback(string message, float fadeDelay = 2f)
    {
        if (impulsePlayer) TriggerHaptic(0.7f, 0.3f); // Intense haptic
        SetFeedbackText(message, Color.red);
        if (audioSource && errorClip) audioSource.PlayOneShot(errorClip);
        // Debug.LogError($"[ERROR] {message}");
        return StartCoroutine(FadeOutText(fadeDelay));
    }

    public void ClearFeedback()
    {
        if (feedbackText) feedbackText.text = "";
        audioSource.Stop();
    }

    void TriggerHaptic(float amplitude, float duration)
    {
        if (impulsePlayer != null)
            impulsePlayer.SendHapticImpulse(amplitude, duration);
    }
}
