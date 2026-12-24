using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SceneController : MonoBehaviour
{
    [SerializeField] GameObject Canvas;

    //GameObject Base;
    GameObject ProjectCodeBase;

    GameObject JobSelectBase;
    GameObject PreviousButton;
    GameObject NextButton;
    GameObject BreakButton;
    GameObject ExitButton;

    const int numOfJobSelectButtons = 15;
    GameObject[] JobSelectButtons;
    GameObject JobInputField;


    GameObject CreateJobButton;


    [SerializeField] ConfirmationController confirmationController;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //
        var Base = Canvas.transform.Find("Base").gameObject;
        ProjectCodeBase = Base.transform.Find("ProjectCodeBase").gameObject;
        JobSelectBase = Base.transform.Find("JobSelectBase").gameObject;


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
            JobSelectButtons[i] = JobSelectBase.transform.Find("JobSelectButton" + i.ToString("00")).gameObject;
            JobSelectButtons[i].SetActive(false);
        }

        var CreateJobBase = Base.transform.Find("CreateJobBase").gameObject;
        JobInputField = CreateJobBase.transform.Find("JobInputField").gameObject;
        CreateJobButton = CreateJobBase.transform.Find("CreateJobButton").gameObject;
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnBreakButtonClicked()
    {
        StartCoroutine(LaunchAndWaitForConfirmationDialog("休憩"));
    }

    public void OnExitButtonClicked()
    {
        StartCoroutine(LaunchAndWaitForConfirmationDialog("就寝"));
    }

    void SetInteractivility(bool interactive)
    {
        PreviousButton.GetComponent<Button>().interactable = interactive;
        NextButton.GetComponent<Button>().interactable = interactive;

        BreakButton.GetComponent<Button>().interactable = interactive;
        ExitButton.GetComponent<Button>().interactable = interactive;

        for(int i = 0; i < numOfJobSelectButtons; i++)
        {
            JobSelectButtons[i].GetComponent<Button>().interactable = interactive;
        }

        JobInputField.GetComponent<TMP_InputField>().interactable = interactive;
        CreateJobButton.GetComponent<Button>().interactable = interactive;
    }

    IEnumerator LaunchAndWaitForConfirmationDialog(string ActionName)
    {
        SetInteractivility(false);
        confirmationController.Confirm(ActionName);
        yield return new WaitUntil( ()=> confirmationController.GetActive() == false );
        SetInteractivility(true);
        yield return null;
    }

}
