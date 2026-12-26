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
    // Internal Data
    RecordManager eventManager;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()

    {
        /* GUIの一番上の階層を取得 */
        var Base = Canvas.transform.Find("Base").gameObject;

        /* プロジェクト選択 */
        ProjectCodeBase = Base.transform.Find("ProjectCodeBase").gameObject;       
    }

    void SetInteractivility(bool isInteractable)
    {
        jobSelectController.SetInteractable(isInteractable);
        jobRegisterController.SetInteractable(isInteractable);
    }



    // Update is called once per frame
    void Update()
    {
        
    }



    private void OnDestroy()
    {

    }

}
