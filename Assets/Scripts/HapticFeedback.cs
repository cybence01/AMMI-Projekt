using UnityEngine;
using Oculus.Haptics;
using UnityEngine.XR.OpenXR.Input;

public class HapticFeedback : MonoBehaviour
{
    public static HapticFeedback Instance { get; private set;}

    [SerializeField] private HapticClip pointClip;
    [SerializeField] private HapticClip buzzClip;

    private HapticClipPlayer pointPlayer;
    private HapticClipPlayer buzzPlayer;

    void Awake()
    {
        Instance = this;
        pointPlayer = new HapticClipPlayer(pointClip);
        buzzPlayer = new HapticClipPlayer(buzzClip);
    }

    public void PlayPoint(Controller controller = Controller.Both) => pointPlayer.Play(controller);
    public void PlayBuzz(Controller controller = Controller.Both) => buzzPlayer.Play(controller);

    void OnDestroy()
    {
        pointPlayer?.Dispose();
        buzzPlayer?.Dispose();
    }
}
