using UnityEngine;

public class AspectRatioKeeper : MonoBehaviour
{
    private const float TargetAspectRatio = 9f / 16f;

    [SerializeField] private int targetWidth;
    [SerializeField] private int targetHeight;
    [SerializeField] private int currentWidth;
    [SerializeField] private int currentHeight;

    [SerializeField] private int lastWidth;
    [SerializeField] private int lastHeight;
    [SerializeField] private int counter ;

    void Start()
    {
        currentWidth = Screen.width;
        currentHeight = Screen.height;

        float currentAspectRatio = (float)currentWidth / currentHeight;
        if (currentAspectRatio == TargetAspectRatio)
        {
            targetWidth = currentWidth;
            targetHeight = currentHeight;

        }

        else if (currentAspectRatio < TargetAspectRatio) // 細すぎたら太くする
        {
            targetWidth = Mathf.RoundToInt(currentHeight * TargetAspectRatio);
            targetHeight = currentHeight;
        }
        else // 太すぎたら縦に伸ばす
        {
            targetWidth = currentWidth;
            targetHeight = Mathf.RoundToInt(currentWidth / TargetAspectRatio);
        }

        Screen.SetResolution(targetWidth, targetHeight, FullScreenMode.Windowed);
        lastWidth  = Screen.width;
        lastHeight = Screen.height;

        counter = 0;
    }
    void Update()
    {
        if (Screen.fullScreenMode != FullScreenMode.Windowed) { return; }

        counter++;
        if(counter < 15) { return ;}
        else { counter = 0; }

        currentWidth  = Screen.width;
        currentHeight = Screen.height;

        if (currentWidth == lastWidth && currentHeight == lastHeight) { return; }

        if (currentWidth <= 0 || currentHeight <= 0)
        {
            return;
        }

        float currentAspectRatio = (float)currentWidth / currentHeight;

        if (currentHeight != targetHeight) // 高さが変わった
        {
            // 横幅を調整
            targetWidth = Mathf.RoundToInt(currentHeight * TargetAspectRatio);
            targetHeight = currentHeight;
        }
        else if (currentWidth != targetWidth)
        { // 幅が変わった
            targetWidth = currentWidth;
            targetHeight = Mathf.RoundToInt(currentWidth / TargetAspectRatio);
        }
        Screen.SetResolution(targetWidth, targetHeight, FullScreenMode.Windowed);
        lastWidth  = Screen.width;
        lastHeight = Screen.height;        

    }
}
