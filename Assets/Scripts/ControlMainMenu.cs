using UnityEngine;
//controlls the menu visibility between main menu and level menu
public class ControlMainMenu : MonoBehaviour
{
    [SerializeField] private GameObject mainMenu;
    [SerializeField] private GameObject levelMenu;

    public void ShowLevels()
    {
        mainMenu.SetActive(false);
        levelMenu.SetActive(true);
    }

    public void ShowMainMenu()
    {
        levelMenu.SetActive(false);
        mainMenu.SetActive(true);
    }
}