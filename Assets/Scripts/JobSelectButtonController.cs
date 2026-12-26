using UnityEngine;
using UnityEngine.EventSystems;

public class JobSelectButtonController : MonoBehaviour, IPointerClickHandler
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        switch (eventData.button)
        {
            case PointerEventData.InputButton.Left:
                OnLeftClickJobSelectButton();
                break;

            case PointerEventData.InputButton.Right:
                OnRightClickJobSelectButton();
                break;
        }
    }

    private void OnLeftClickJobSelectButton()
    {
        Debug.Log("左クリックされました");
    }

    private void OnRightClickJobSelectButton()
    {
        Debug.Log("右クリックされました");
    }
}
