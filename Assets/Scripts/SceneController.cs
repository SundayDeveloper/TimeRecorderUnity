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

    GameObject ProjectCodeBase;
    [SerializeField] ProjectCodeSelectorController projectCodeSelectorController;
    [SerializeField] JobSelectController jobSelectController;
    [SerializeField] JobRegisterController jobRegisterController;

    [SerializeField] bool IsInitialized = false;

    enum FocusedBase
    {
        None,
        ProjectCodeSelector,
        JobSelect,
        JobRegister,
    }

    [SerializeField] public FocusStatus focusStatus;

    [SerializeField] FocusedBase focusedBase;

    // Internal Data
    RecordManager eventManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()

    {
        /* GUIの一番上の階層を取得 */
        var Base = Canvas.transform.Find("Base").gameObject;

        /* プロジェクト選択 */
        ProjectCodeBase = Base.transform.Find("ProjectCodeBase").gameObject;       

        /**/
        focusedBase = FocusedBase.None;
        focusStatus = FocusStatus.NotFocused;
    }

    void FindBaseRequiringFocus()
    {
        if (projectCodeSelectorController.focusStatus == FocusStatus.RequireFocus)
        {
            focusedBase = FocusedBase.ProjectCodeSelector;
            focusStatus = FocusStatus.RequireFocus;
        }
        else if (jobSelectController.focusStatus == FocusStatus.RequireFocus)
        {
            focusedBase = FocusedBase.JobSelect;
            focusStatus = FocusStatus.RequireFocus;
        }
        else if (jobRegisterController.focusStatus == FocusStatus.RequireFocus)
        {
            focusedBase = FocusedBase.JobRegister;
            focusStatus = FocusStatus.RequireFocus;
        }
    }

    void FocusBase()
    {
        switch (focusedBase)
        {
            case FocusedBase.ProjectCodeSelector :
                projectCodeSelectorController.focusStatus = FocusStatus.IsFocused;
                jobSelectController.SetInteractable(false);
                jobRegisterController.SetInteractable(false);
                break;
            case FocusedBase.JobSelect:
                projectCodeSelectorController.SetInteractable(false);
                jobSelectController.focusStatus = FocusStatus.IsFocused;
                jobRegisterController.SetInteractable(false);
                break;
            case FocusedBase.JobRegister:
                projectCodeSelectorController.SetInteractable(false);
                jobSelectController.SetInteractable(false);
                jobRegisterController.focusStatus = FocusStatus.IsFocused;
                break;
        }
        focusStatus = FocusStatus.IsFocused;
    }

    void FindBaseRequiringUnfocus()
    {

        if (projectCodeSelectorController.focusStatus == FocusStatus.RequireUnfocus)
        {
            focusStatus = FocusStatus.RequireUnfocus;
        }
        else if (jobSelectController.focusStatus == FocusStatus.RequireUnfocus)
        {
            focusStatus = FocusStatus.RequireUnfocus;
        }
        else if (jobRegisterController.focusStatus == FocusStatus.RequireUnfocus)
        {
            focusStatus = FocusStatus.RequireUnfocus;
        }
    }

    void UnfocusBase()
    {
        projectCodeSelectorController.SetInteractable(true);
        jobSelectController.SetInteractable(true);
        jobRegisterController.SetInteractable(true);

        projectCodeSelectorController.focusStatus = FocusStatus.NotFocused;
        jobSelectController.focusStatus = FocusStatus.NotFocused;
        jobRegisterController.focusStatus = FocusStatus.NotFocused;

        if (focusedBase == FocusedBase.JobRegister)
        {            
            jobSelectController.RespondToJobRegister(jobRegisterController.GetJobNames());
            jobRegisterController.SaveJobNames(jobSelectController.GetJobNames());
        }

        focusedBase = FocusedBase.None;
        focusStatus = FocusStatus.NotFocused;
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsInitialized)
        {
            IsInitialized = true;
            // ジョブ名の読み込み
            jobRegisterController.LoadJobNames();
            jobSelectController.RespondToJobLoad(jobRegisterController.GetJobNames());
        }

        switch (focusStatus)
        {
            case FocusStatus.NotFocused:
                FindBaseRequiringFocus();
                break;
            case FocusStatus.RequireFocus:
                FocusBase();
                break;
            case FocusStatus.IsFocused:
                FindBaseRequiringUnfocus();
                break;
            case FocusStatus.RequireUnfocus:
                UnfocusBase();
                break;
        }
 
    }

    private void OnDestroy()
    {

    }

}
