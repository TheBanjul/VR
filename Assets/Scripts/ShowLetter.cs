using UnityEngine;
 //controlls what letter will be shown
public class ShowLetter : MonoBehaviour
{
    [SerializeField] private GameObject[] letters;
    [SerializeField] private GameObject LetterSelected;

    public void Hide()
    {
        LetterSelected.SetActive(false);
    }

    //selects the letter based on what you pressed on level screen
    public void ShowSelectedLetter()
    {
        int letterIndex = ChangeScene.selectedLetter;
        LetterSelected = letters[letterIndex];

        for (int i = 0; i < letters.Length; i++)
        {
            letters[i].SetActive(i == letterIndex);
        }
    }

    public void Show()
    {
        LetterSelected.SetActive(true);
    }
}