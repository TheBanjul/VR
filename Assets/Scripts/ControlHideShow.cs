using UnityEngine;
//controlls the menu visibility between object A and object B
public class ControlHideShow : MonoBehaviour
{
    [SerializeField] private GameObject objectToHide;
    [SerializeField] private GameObject objectToShow;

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
}