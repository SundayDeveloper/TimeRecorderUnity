using  System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ConfirmationController : MonoBehaviour
{
    [SerializeField] GameObject ConfirmBase;
    TMP_Text ConfirmText;

    [System.NonSerialized] public bool? answer;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {   
        var ConfirmTextBase = ConfirmBase.transform.Find("ConfirmTextBase").gameObject;
        ConfirmText = ConfirmTextBase.transform.Find("ConfirmText").GetComponent<TMP_Text>();
        ConfirmBase.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Confirm(string ActionName, bool IsFullText = false)
    {
        if (IsFullText)
        {
            ConfirmText.text = ActionName;
        }
        else
        {
            ConfirmText.text = $"本当に{ActionName}しますか？";
        }
        ConfirmBase.SetActive(true);
    }

    public bool? activeSelf
    { 
        get { return ConfirmBase.activeSelf; }
        private set { }
    }

    public void OnYesButtonClicked()
    {
        answer = true;
        ConfirmBase.SetActive(false);
    }

    public void OnNoButtonClicked()
    {
        answer = false;
        ConfirmBase.SetActive(false);
    }

}
