using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class SceneController : MonoBehaviour
{
    // Top 
    [SerializeField] GameObject Canvas;

    // Project Code 
    GameObject ProjectCodeBase;

    // Job Selection
    GameObject JobSelectBase;
    GameObject PreviousButton;
    GameObject NextButton;
    GameObject BreakButton;
    GameObject ExitButton;

    const int numOfJobSelectButtons = 15;
    [SerializeField] int numberOfJobPages;
    [SerializeField] int CurrentJobPage;

    GameObject[] JobSelectButtons;

    // Job Registration 
    GameObject JobInputField;
    GameObject CreateJobButton;

    // Confirmation
    [SerializeField] ConfirmationController confirmationController;

    // Internal Data
    RecordManager eventManager;
    List<string> jobNames;
    RecordManager jobManager;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        /* GUIの一番上の階層を取得 */
        var Base = Canvas.transform.Find("Base").gameObject;

        /* プロジェクト選択 */
        ProjectCodeBase = Base.transform.Find("ProjectCodeBase").gameObject;

        /* ジョブ選択 */
        JobSelectBase = Base.transform.Find("JobSelectBase").gameObject;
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

        /* ジョブの登録 */
        var CreateJobBase = Base.transform.Find("CreateJobBase").gameObject;
        JobInputField = CreateJobBase.transform.Find("JobInputField").gameObject;
        CreateJobButton = CreateJobBase.transform.Find("CreateJobButton").gameObject;
        
    }

    void SetInteractivility(bool interactive)
    {
        PreviousButton.GetComponent<Button>().interactable = interactive;
        NextButton.GetComponent<Button>().interactable = interactive;

        BreakButton.GetComponent<Button>().interactable = interactive;
        ExitButton.GetComponent<Button>().interactable = interactive;

        for (int i = 0; i < numOfJobSelectButtons; i++)
        {
            JobSelectButtons[i].GetComponent<Button>().interactable = interactive;
        }

        JobInputField.GetComponent<TMP_InputField>().interactable = interactive;
        CreateJobButton.GetComponent<Button>().interactable = interactive;
    }


    IEnumerator RecordJob(string ActionName)
    {
        SetInteractivility(false);
        confirmationController.Confirm(ActionName);
        yield return new WaitUntil(() => confirmationController.activeSelf == false);
        SetInteractivility(true);

        if(confirmationController.answer == true)
        {
            Debug.Log($"{ActionName}を開始します。");
        }
        else
        {
            Debug.Log($"{ActionName}をキャンセルしました。");
        }
        yield return null;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnBreakButtonClicked()
    {
        StartCoroutine(RecordJob("休憩"));
    }

    public void OnExitButtonClicked()
    {
        StartCoroutine(TerminateApplication());
    }

    IEnumerator TerminateApplication()
    {
        //
        SetInteractivility(false);
        confirmationController.Confirm("就寝");
        yield return new WaitUntil(() => confirmationController.activeSelf == false);        
        if (confirmationController.answer == false)
        {
            SetInteractivility(true);
            yield break;
        }

        //
        yield return new WaitForSeconds(1.0f);
        //
        confirmationController.Confirm("本当ですね?", true);
        yield return new WaitUntil(() => confirmationController.activeSelf == false);
        if (confirmationController.answer == false)
        {
            SetInteractivility(true);
            yield break;
        }

        // ここに終了処理を書く
        Debug.Log("終了処理は未実装です。");
    }

    private void OnDestroy()
    {

    }

}
