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
    enum FocusedBase
    {
        None,
        ProjectCodeSelector,
        JobSelect,
        JobRegister,
    }

    FocusStatus? focusStatus;

    FocusedBase focusedBase;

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

    void UnfocusBase()
    {
        projectCodeSelectorController.SetInteractable(true);
        jobSelectController.SetInteractable(true);
        jobRegisterController.SetInteractable(true);

        projectCodeSelectorController.focusStatus = FocusStatus.NotFocused;
        jobSelectController.focusStatus = FocusStatus.NotFocused;
        jobRegisterController.focusStatus = FocusStatus.NotFocused;

        focusedBase = FocusedBase.None;
        focusStatus = FocusStatus.NotFocused;
    }

    // Update is called once per frame
    void Update()
    {
        if (focusedBase == FocusedBase.None)
        {
            FindBaseRequiringFocus();
            return;
        }

        if (focusStatus == FocusStatus.RequireFocus)
        {
            FocusBase();
        }

        if (focusStatus == FocusStatus.RequireUnfocus)
        {
            UnfocusBase();
        }

    }

    private void OnDestroy()
    {

    }

}
