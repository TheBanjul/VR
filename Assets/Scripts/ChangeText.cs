using UnityEngine;

public class ChangeText : MonoBehaviour
{
    //change the text to have percentage similiarity
    [SerializeField] private CaclulateSimilarity comparison;
    [SerializeField] private TextMesh resultText;

    void Update()
    {
        resultText.text = comparison.SimilarityCalculated.ToString("F1") + "%";
    }
}
