using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class GameTimer : MonoBehaviour
{
    public static GameTimer Instance { get; private set; }

    [SerializeField] private float fontSize = 24f;
    [SerializeField] private float leftMargin = 24f;
    [SerializeField] private float bottomMargin = 24f;

    private float elapsedTime;
    private TextMeshProUGUI timerText;
    private bool isRunning = true;

    private void Awake()
    {
        Instance = this;

        GameObject timerCanvasObject = new GameObject("TimerCanvas");
        Canvas timerCanvas = timerCanvasObject.AddComponent<Canvas>();
        timerCanvas.renderMode = RenderMode.ScreenSpaceCamera;
        timerCanvas.worldCamera = Camera.main;
        timerCanvas.planeDistance = 0.5f;
        timerCanvasObject.AddComponent<CanvasScaler>();
        timerCanvasObject.AddComponent<GraphicRaycaster>();

        GameObject timerTextObject = new GameObject("TimerText");
        timerTextObject.transform.SetParent(timerCanvasObject.transform, false);

        timerText = timerTextObject.AddComponent<TextMeshProUGUI>();
        timerText.font = TMP_Settings.defaultFontAsset;
        timerText.fontSize = fontSize;
        timerText.alignment = TextAlignmentOptions.BottomLeft;
        timerText.color = Color.white;
        timerText.raycastTarget = false;

        RectTransform rectTransform = timerText.rectTransform;
        rectTransform.anchorMin = Vector2.zero;
        rectTransform.anchorMax = Vector2.zero;
        rectTransform.pivot = Vector2.zero;
        rectTransform.anchoredPosition = new Vector2(leftMargin, bottomMargin);
        rectTransform.sizeDelta = new Vector2(180f, 50f);
    }

    private void Update()
    {
        if (!isRunning)
        {
            return;
        }

        elapsedTime += Time.deltaTime;
        int minutes = Mathf.FloorToInt(elapsedTime / 60f);
        int seconds = Mathf.FloorToInt(elapsedTime % 60f);
        timerText.text = $"{minutes:00}:{seconds:00}";
    }

    public void StopTimer()
    {
        isRunning = false;
    }
}
