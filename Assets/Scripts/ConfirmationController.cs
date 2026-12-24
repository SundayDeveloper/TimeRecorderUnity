using TMPro;
using Unity.VisualScripting;
using UnityEngine;

public class ConfirmationController : MonoBehaviour
{
    [SerializeField] GameObject ConfirmBase;
    TMP_Text ConfirmText;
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

    public void Confirm(string ActionName)
    {
        ConfirmText.text = $"本当に{ActionName}しますか？";
        ConfirmBase.SetActive(true);
    }

    public bool GetActive()
    {
        return ConfirmBase.activeSelf;
    }

    public void OnYesButtonClicked()
    {
        ConfirmBase.SetActive(false);
    }

    public void OnNoButtonClicked()
    {
        ConfirmBase.SetActive(false);
    }

}
