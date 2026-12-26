using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class JobRegisterController : MonoBehaviour
{
    [SerializeField] GameObject JobRegisterBase;
    GameObject JobInputField;
    GameObject JobRegisterButton;

    List<string> jobNames;
    RecordManager jobManager;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        JobInputField     = JobRegisterBase.transform.Find(nameof(JobInputField)).gameObject;
        JobRegisterButton = JobRegisterBase.transform.Find(nameof(JobRegisterButton)).gameObject;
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

    void OnJobRegisterButtonClicked()
    {
        
    }
}
