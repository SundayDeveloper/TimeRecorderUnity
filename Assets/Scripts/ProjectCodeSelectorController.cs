using UnityEngine;

public class ProjectCodeSelectorController : MonoBehaviour
{   
    [SerializeField] GameObject ProjectCodeSelector;
    [SerializeField] public FocusStatus focusStatus;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        focusStatus = FocusStatus.NotFocused;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void SetInteractable(bool isInteractable)
    {
        ProjectCodeSelector.SetActive(isInteractable);
    }
}
