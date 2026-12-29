using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using Unity.VisualScripting;

public class JobRegisterController : MonoBehaviour
{
    [SerializeField] GameObject JobRegisterBase;
    GameObject JobInputField;
    GameObject JobRegisterButton;

    [SerializeField] GameObject MessageBox;
    GameObject MessageText;
    string messageToShow;

    [SerializeField] public FocusStatus focusStatus;

    [SerializeField] List<string> jobNames;
    RecordManager jobManager;

    public List<string> GetJobNames()
    {
        return new List<string>(jobNames);
    }

    public void SaveJobNames(List<string> joNamesLast)
    {
        var filename = "jobnames.txt";
        this.jobManager.ClearEvents();
        DateTime now = DateTime.Now;
        for (int i = 0; i < joNamesLast.Count; i++)
        {
            jobManager.AddEvent(joNamesLast[i], now.AddMinutes((double)i));
        }
        jobManager.SaveEventFile(filename);
    }

    public void LoadJobNames()
    {
        var filename = "jobnames.txt";
        if (!File.Exists(filename)) { return; }
        Debug.Log($"Loading job names from {filename}");
        jobManager.LoadEventFile(filename);
        jobNames = new List<string>(jobManager.GetEventName());        
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //
        JobInputField     = JobRegisterBase.transform.Find(nameof(JobInputField)).gameObject;
        JobRegisterButton = JobRegisterBase.transform.Find(nameof(JobRegisterButton)).gameObject;
        //
        MessageBox.SetActive(false);
        MessageText = MessageBox.transform.Find(nameof(MessageText)).gameObject;
        //
        focusStatus = FocusStatus.NotFocused;
        //
        jobNames = new List<string>();
        jobManager = new RecordManager();
        //
        focusStatus = FocusStatus.NotFocused;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetInteractable(bool isInteractable)
    {
        JobInputField    .GetComponent<TMP_InputField>().interactable = isInteractable;
        JobRegisterButton.GetComponent<Button>().interactable         = isInteractable;
    }

    public void OnJobRegisterButtonClicked()
    {

        StartCoroutine( RegisterJob() );        
    }

    public void OnMessageBoxOKButtonClicked()
    {
        MessageBox.SetActive(false);
    }

    IEnumerator RegisterJob()
    {
        focusStatus = FocusStatus.RequireFocus;
        yield return new WaitForSeconds(0.1f);

        var jobName = JobInputField.GetComponent<TMP_InputField>().text.Trim();
        bool requireMessage = false;
        
        if (jobName.Length == 0)
        {
            requireMessage = true;
            messageToShow = "ジョブ名欄が未記入です。";

        }
        else if (jobNames.Contains(jobName))
        {
            requireMessage = true;
            messageToShow = $"ジョブ名「{jobName}」は登録済みです。";
        }

        if (requireMessage)
        {
            MessageText.GetComponent<TMP_Text>().text = messageToShow;
            MessageBox.SetActive(true);
            yield return new WaitUntil( () => MessageBox.activeSelf == false );
            MessageBox.SetActive(false);
            JobInputField.GetComponent<TMP_InputField>().text = "";
            focusStatus = FocusStatus.RequireUnfocus;
            yield break;            
        }

        jobNames.Add(jobName);
        jobManager.AddEvent(jobName);

        JobInputField.GetComponent<TMP_InputField>().text = "";

        focusStatus = FocusStatus.RequireUnfocus;

        yield return null;
    }
}
