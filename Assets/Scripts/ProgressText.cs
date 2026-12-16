using UnityEngine;

public class ProgressText : MonoBehaviour
{
    private void OnEnable() //when enabled, it will return data saved by playerdata.cs
    {
        TextMesh text = GetComponent<TextMesh>();
        text.text = "Your Progress\n";
        
        var scores = PlayerData.GetScores();

        for (int i = 0; i < scores.Count; i++)
        {
            text.text = text.text + scores[i].letter + ": " + scores[i].percentage + "%\n";
        }
    }
}
