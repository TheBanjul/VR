using System.Collections.Generic;
using UnityEngine;

public class LetterScore
{
    public string letter;
    public float percentage;
}

public class PlayerData : MonoBehaviour
{
    public static List<LetterScore> GetScores()
    {

        List<LetterScore> result = new List<LetterScore>();

        for (int i = 0; i < 27; i++) //for loop for all letter scores, cat is 27
        {
            string letter = ((char)('A' + i)).ToString();
            if (i == 26) //adds cat
                letter = "Cat";
            int rawScore = PlayerPrefs.GetInt(Prefix + letter, -1);
            if (rawScore < 1) //should remove the letter if no score is saved
                continue;
            result.Add(new LetterScore{letter = letter, percentage = rawScore / 10f});
        }

        return result;
    }

    private const string Prefix = "Score: ";

    public static bool SaveScore(int letterIndex, float score) //score saving
    {
        // letter converted into number and then into a string
        string letter = ((char)('A' + letterIndex)).ToString();
        int oneDp = Mathf.RoundToInt(score * 10f);
        if (letterIndex == 26)
            letter = "Cat";

        PlayerPrefs.SetInt(Prefix + letter, oneDp);
        PlayerPrefs.Save();

        return true;
    }
}
