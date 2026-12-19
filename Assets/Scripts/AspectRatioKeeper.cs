using TMPro;
using UnityEngine;
using UnityEngine.Timeline;

public class AspectRatioKeeper : MonoBehaviour
{
    private const float TargetAspectRatio = 9f / 16f;

    [SerializeField] private int targetWidth;
    [SerializeField] private int targetHeight;
    [SerializeField] private int currentWidth;
    [SerializeField] private int currentHeight;
    [SerializeField] private int lastWidth;
    [SerializeField] private int lastHeight;
    [SerializeField] GameObject BaseText;
    private int frames_window_size_is_not_changed_for;

    void Start()
    {
        currentWidth  = Screen.width;
        currentHeight = Screen.height;

        targetWidth = currentWidth;
        targetHeight = Mathf.RoundToInt(targetWidth / TargetAspectRatio);

        Screen.SetResolution(targetWidth, targetHeight, FullScreenMode.Windowed);
        //BaseText.GetComponent<TMP_Text>().text = "勤怠ぽちっと記録くん---";
    }

    void Update()
    {
        //BaseText.GetComponent<TMP_Text>().text = "勤怠ぽちっと記録くん---";

        lastWidth = currentWidth;
        lastHeight = currentHeight;

        currentWidth = Screen.width;
        currentHeight = Screen.height;

        if (currentWidth != lastWidth || currentHeight != lastHeight) 
        {
            frames_window_size_is_not_changed_for = 0;
            return; 
        }
        ++frames_window_size_is_not_changed_for;
        if (frames_window_size_is_not_changed_for < 10) { return; }

        //BaseText.GetComponent<TMP_Text>().text = "勤怠ぽちっと記録くん+++";
        if (currentWidth == targetWidth && currentHeight == targetHeight)
        {          
            return;
        }

        var prevTargetWidth = targetWidth;

        //BaseText.GetComponent<TMP_Text>().text = "勤怠ぽちっと記録くん***";
        if (currentWidth != prevTargetWidth)
        {
            targetWidth = currentWidth;
            targetHeight = Mathf.RoundToInt(targetWidth / TargetAspectRatio);
        }
        else
        {
            targetHeight = currentHeight;
            targetWidth = Mathf.RoundToInt(targetHeight * TargetAspectRatio);
        }

        Screen.SetResolution(targetWidth, targetHeight, FullScreenMode.Windowed);
    }

}
