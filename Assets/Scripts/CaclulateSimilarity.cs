using System.Collections.Generic;
using UnityEngine;

public class CaclulateSimilarity : MonoBehaviour
{
    // variables and connections
    private const int MinimumPointCount = 4;
    private const float SamplingAllowance = 0.025f;
    private bool compare;
    public float SimilarityCalculated;

    [SerializeField] private LightTrail lightTrail;
    [SerializeField] private Transform perfectLetters; // compare based on chosen letter
    [SerializeField] private Transform perfectShape;
    [SerializeField, Range(0.01f, 0.5f)] private float similarityTolerance = 0.20f;

    public void CompareOn() //lets algo run
    {
        perfectShape = perfectLetters.GetChild(ChangeScene.selectedLetter); // get the perfect letter
        compare = true;
    }

    private void Update()
    {
        if (!compare)
            return;

        compare = false;
        // list of recorded positions for reference and recorded
        IReadOnlyList<Vector3> recorded = lightTrail.RecordedPositions;
        var reference = new List<Vector3>();
        Transform[] points = perfectShape.GetComponentsInChildren<Transform>(true);

        for (int i = 0; i < points.Length; i++)
        {
            Transform point = points[i];
            if (point != perfectShape && point.childCount == 0)
            {
                reference.Add(point.position);
            }
        }
        
        //validation
        if (recorded.Count < MinimumPointCount)
        {
            Debug.LogWarning("Record more points.");
            return;
        }

        if (reference.Count < MinimumPointCount)
        {
            Debug.LogWarning("Reference needs more points.");
            return;
        }

        //perform calculations to get valid positions
        TryNormalize(reference, out Vector3[] normalizedReference);
        TryNormalize(recorded, out Vector3[] normalizedRecording);

        //perform similarity calculations
        float drawingMatch = CalculateMatch(normalizedRecording, normalizedReference);
        float referenceMatch = CalculateMatch(normalizedReference, normalizedRecording);

        //OUTPUT ------------------------------------------------------------
        float similarity = drawingMatch * referenceMatch * 100f;
        Debug.Log("Shape similarity: " + similarity.ToString("F1") + "%");
        SimilarityCalculated = similarity;
        PlayerData.SaveScore(ChangeScene.selectedLetter, similarity);
    }

    //normalization requires list of points, and outputed version of those points.
    private static bool TryNormalize(IReadOnlyList<Vector3> points, out Vector3[] normalized)
    {
        normalized = null;
        Vector3 min = points[0];
        Vector3 max = points[0];

        //loop through points to find minimax and then centre.
        //this is so that you can actually compare the points between reference and recorded
        //in general moves the centre to 0,0,0 and then compares the relative-
        //position of the points to the center.

        for (int i = 0; i < points.Count; i++)
        {
            Vector3 point = points[i];
            min = Vector3.Min(min, point);
            max = Vector3.Max(max, point);
        }

        //finds vector rectangle size to find centre
        Vector3 size = max - min;
        float scale = Mathf.Max(size.x, size.y); //removed Z axis to ignore depth as it can mess with calculations

        Vector3 center = min + size * 0.5f;
        normalized = new Vector3[points.Count];

        for (int i = 0; i < points.Count; i++)
        {
            Vector3 flatPoint = points[i] - center; // take calcs without z
            flatPoint.z = 0f;
            normalized[i] = flatPoint / scale; //scale used to scale both arrays so that they can be compared properly
        }
        //array normalized
        return true;
    }

    private float CalculateMatch(IReadOnlyList<Vector3> source, IReadOnlyList<Vector3> target)
    {
        //calculation to find closest points between source and target lists.
        float total = 0f;
        for (int i = 0; i < source.Count; i++)
        {
            float closestSquared = float.PositiveInfinity;
            for (int j = 0; j < target.Count; j++)
            {
                //find closest point between both arrays
                Vector3 offset = source[i] - target[j];
                float distanceSquared = offset.sqrMagnitude;
                if (distanceSquared < closestSquared)
                    {
                        closestSquared = distanceSquared;
                    }
            }
            //allow tolerence
            float difference = Mathf.Max(0f, Mathf.Sqrt(closestSquared) - SamplingAllowance);
            total = total + Mathf.Clamp01(1f - difference / similarityTolerance);
        }

        return total / source.Count;
    }
}
