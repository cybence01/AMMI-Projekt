using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;
using UnityEngine.XR.Interaction.Toolkit.Interactables;

public class GameModeToggle : MonoBehaviour
{
    [Header("Mode parents")]
    [SerializeField] private GameObject normalModeParent;  // parent of the normal beer pong ball
    [SerializeField] private GameObject soundModeParent;   // parent of the sound pong ball / spawner

    [Header("Button")]
    [SerializeField] private XRSimpleInteractable button;

    [Header("Optional feedback")]
    [SerializeField] private Renderer buttonRenderer;
    [SerializeField] private Color normalColor = Color.green;
    [SerializeField] private Color soundColor = Color.blue;
    [SerializeField] private AudioSource clickSound;

    private bool soundMode = false;

    private void OnEnable()
    {
        button.selectEntered.AddListener(OnPressed);
    }

    private void OnDisable()
    {
        button.selectEntered.RemoveListener(OnPressed);
    }

    private void Start()
    {
        ApplyMode();
    }

    private void OnPressed(SelectEnterEventArgs args)
    {
        soundMode = !soundMode;
        ApplyMode();
        if (clickSound != null) clickSound.Play();
    }

    private void ApplyMode()
    {
        normalModeParent.SetActive(!soundMode);
        soundModeParent.SetActive(soundMode);

        if (buttonRenderer != null)
            buttonRenderer.material.color = soundMode ? soundColor : normalColor;
    }
}