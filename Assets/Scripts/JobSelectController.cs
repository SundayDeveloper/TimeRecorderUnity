using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class JobSelectController : MonoBehaviour
{
    [SerializeField] GameObject JobSelectBase;
    GameObject PreviousButton;
    GameObject NextButton;
    GameObject BreakButton;
    GameObject ExitButton;

    const int numOfJobSelectButtons = 15;
    [SerializeField] int numberOfJobPages;
    [SerializeField] int CurrentJobPage;

    GameObject[] JobSelectButtons;
    [SerializeField] List<string> jobNames;

    [SerializeField] ConfirmationController confirmationController;

    [SerializeField] public FocusStatus focusStatus;
    public List<string> GetJobNames()
    {
        return new List<string>(jobNames);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //
        JobSelectButtons = new GameObject[numOfJobSelectButtons];
        for (int i = 0; i < numOfJobSelectButtons; i++)
        {
            // iをゼロつめして二桁にする
            JobSelectButtons[i] = JobSelectBase.transform.Find("JobSelectButton" + i.ToString("00")).gameObject;
            JobSelectButtons[i].SetActive(false);
        }

        //　
        BreakButton = JobSelectBase.transform.Find(nameof(BreakButton)).gameObject;
        BreakButton.SetActive(true);

        ExitButton = JobSelectBase.transform.Find(nameof(ExitButton)).gameObject;
        ExitButton.SetActive(true);

        // 
        PreviousButton = JobSelectBase.transform.Find(nameof(PreviousButton)).gameObject;
        PreviousButton.SetActive(false);

        NextButton = JobSelectBase.transform.Find(nameof(NextButton)).gameObject;
        NextButton.SetActive(false);

        //
        focusStatus = FocusStatus.NotFocused;
    }

    public void SetInteractable(bool isInteractable)
    {
        PreviousButton.GetComponent<Button>().interactable = isInteractable;
        NextButton.GetComponent<Button>().interactable = isInteractable;

        BreakButton.GetComponent<Button>().interactable = isInteractable;
        ExitButton.GetComponent<Button>().interactable = isInteractable;

        for (int i = 0; i < numOfJobSelectButtons; i++)
        {
            JobSelectButtons[i].GetComponent<Button>().interactable = isInteractable;
        }

    }

    // Update is called once per frame
    void Update()
    {

    }

    public void RespondToJobLoad(List<string> jobNamesLoaded)
    {
        if (jobNamesLoaded == null || jobNamesLoaded.Count == 0) { return; }

        jobNames = jobNamesLoaded;
        numberOfJobPages = Mathf.CeilToInt((float)jobNames.Count / numOfJobSelectButtons);
        CurrentJobPage = 0;

        UpdateJobSelectButtons();
    }

    public void RespondToJobRegister(List<string> jobNamesNew)
    {
        if (jobNamesNew == null || jobNamesNew.Count == 0) { return; }
        if (jobNames != null && jobNamesNew.SequenceEqual(jobNames)) { return; }

        jobNames = jobNamesNew;
        numberOfJobPages = Mathf.CeilToInt((float)jobNames.Count / numOfJobSelectButtons);
        CurrentJobPage = numberOfJobPages - 1;

        UpdateJobSelectButtons();
    }

    public void UpdateJobSelectButtons()
    {
        var jobIndexBegin = CurrentJobPage * numOfJobSelectButtons;
        var jobIndexEnd   = Mathf.Min(jobIndexBegin + numOfJobSelectButtons, jobNames.Count);
        var numberOfActiveButtons = jobIndexEnd - jobIndexBegin;

        for (int iButton = 0; iButton < numberOfActiveButtons; iButton++)
        {
            Debug.Log($"Setting job select button {iButton}/{JobSelectButtons.Length} to jobNames {jobIndexBegin + iButton} / {jobNames.Count}");
            JobSelectButtons[iButton].GetComponentInChildren<TMPro.TMP_Text>().text = jobNames[jobIndexBegin + iButton];
        }
        for (int iButton = 0; iButton < numberOfActiveButtons; iButton++)
        {
            JobSelectButtons[iButton].SetActive(true);            
        }
        for (int iButton = numberOfActiveButtons; iButton < numOfJobSelectButtons; iButton++)
        {
            JobSelectButtons[iButton].SetActive(false);
        }

        PreviousButton.SetActive(CurrentJobPage > 0);
        NextButton    .SetActive(CurrentJobPage < numberOfJobPages - 1);
    }

    public void OnPreviousButtonClicked()
    {
        --CurrentJobPage;
        UpdateJobSelectButtons();
    }

    public void OnNextButtonClicked()
    {
        ++CurrentJobPage;
        UpdateJobSelectButtons();
    }
    IEnumerator RecordJob(string ActionName)
    {
        focusStatus = FocusStatus.RequireFocus;
        yield return new WaitForSeconds(0.1f);

        SetInteractable(false);
        confirmationController.Confirm(ActionName);
        yield return new WaitUntil(() => confirmationController.activeSelf == false);
        SetInteractable(true);

        if (confirmationController.answer == true)
        {
            Debug.Log($"{ActionName}を開始します。");
        }
        else
        {
            Debug.Log($"{ActionName}をキャンセルしました。");
        }

        focusStatus = FocusStatus.RequireUnfocus;
        yield return null;
    }

    public void OnBreakButtonClicked()
    {

        StartCoroutine(RecordJob("休憩"));
    }

    IEnumerator TerminateApplication()
    {
        focusStatus = FocusStatus.RequireFocus;
        yield return new WaitForSeconds(0.1f);

        //
        SetInteractable(false);
        confirmationController.Confirm("就寝");
        yield return new WaitUntil(() => confirmationController.activeSelf == false);        
        if (confirmationController.answer == false)
        {
            SetInteractable(true);
            focusStatus = FocusStatus.RequireUnfocus;
            yield break;
        }

        //
        yield return new WaitForSeconds(1.0f);
        //
        confirmationController.Confirm("本当ですね?", true);
        yield return new WaitUntil(() => confirmationController.activeSelf == false);
        if (confirmationController.answer == false)
        {
            SetInteractable(true);
            focusStatus = FocusStatus.RequireUnfocus;
            yield break;
        }

        // ここに終了処理を書く
        Debug.Log("終了処理は未実装です。");
        SetInteractable(true);
        focusStatus = FocusStatus.RequireUnfocus;
    }


    public void OnExitButtonClicked()
    {
        StartCoroutine(TerminateApplication());
    }


}
