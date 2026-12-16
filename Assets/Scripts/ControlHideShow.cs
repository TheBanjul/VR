using UnityEngine;
//controlls the menu visibility between object A and object B
public class ControlHideShow : MonoBehaviour
{
    [SerializeField] private GameObject objectToHide;
    [SerializeField] private GameObject objectToShow;
    [SerializeField] private GameObject Switch;

    public void Hide()
    {
        objectToHide.SetActive(false);
        objectToShow.SetActive(true);
    }

    public void Show()
    {
        objectToShow.SetActive(false);
        objectToHide.SetActive(true);
    }
    public void SwitchOnOff()
    {
        if (Switch.activeSelf)
        {
            Switch.SetActive(false);
        }
        else
        {
            Switch.SetActive(true);
        }
    }
}