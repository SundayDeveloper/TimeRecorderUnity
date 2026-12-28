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
    [SerializeField] JobRegisterController jobRegisterController;
    [SerializeField] JobSelectController jobSelectController;

    enum FocusedBase
    {
        None,
        ProjectCode,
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

    void SetInteractivility(bool isInteractable)
    {
        jobSelectController.SetInteractable(isInteractable);
        jobRegisterController.SetInteractable(isInteractable);
    }

    void FindBaseRequiringFocus()
    {
        if (jobSelectController.focusStatus == FocusStatus.RequireFocus)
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
            case FocusedBase.JobSelect:
                jobSelectController.focusStatus = FocusStatus.IsFocused;
                jobRegisterController.SetInteractable(false);
                break;
            case FocusedBase.JobRegister:
                jobSelectController.SetInteractable(false);
                jobRegisterController.focusStatus = FocusStatus.IsFocused;
                break;
        }
        focusStatus = FocusStatus.IsFocused;
    }

    void UnfocusBase()
    {
        jobSelectController.SetInteractable(true);
        jobRegisterController.SetInteractable(true);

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
