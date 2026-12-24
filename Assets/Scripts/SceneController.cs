using UnityEngine;

public class SceneController : MonoBehaviour
{
    [SerializeField] GameObject Canvas;
    GameObject PreviousButton;
    GameObject NextButton;
    GameObject BreakButton;
    GameObject ExitButton;
    const int numOfJobSelectButtons = 15;
    GameObject[] JobSelectButtons;
    GameObject ConfirmBase;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //
        var Base = Canvas.transform.Find("Base");
        var JobSelectBase = Base.transform.Find("JobSelectBase");

        // 
        PreviousButton = JobSelectBase.transform.Find(nameof(PreviousButton)).gameObject;
        PreviousButton.SetActive(false);

        NextButton = JobSelectBase.transform.Find(nameof(NextButton)).gameObject;
        NextButton.SetActive(false);

        //
        BreakButton = JobSelectBase.transform.Find(nameof(BreakButton)).gameObject;
        BreakButton.SetActive(true);

        ExitButton = JobSelectBase.transform.Find(nameof(ExitButton)).gameObject;
        ExitButton.SetActive(true);

        JobSelectButtons = new GameObject[numOfJobSelectButtons];
        for (int i = 0; i < numOfJobSelectButtons; i++)
        {
            // iをゼロつめして二桁にする
            Debug.Log(i);
            JobSelectButtons[i] = JobSelectBase.transform.Find("JobSelectButton" + i.ToString("00")).gameObject;
            JobSelectButtons[i].SetActive(false);
        }

        ConfirmBase = Canvas.transform.Find(nameof(ConfirmBase)).gameObject;
        ConfirmBase.SetActive(false);
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
