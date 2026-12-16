using UnityEngine;
using System.Collections.Generic;

public class LightTrail : MonoBehaviour
{
    // wand variables
    [SerializeField] private GameObject LightObject;
    [SerializeField] private Transform wandTip;
    [SerializeField, Min(0.001f)] private float spacing = 0.04f;
    //record positions
    private List<Vector3> recordedPositions = new List<Vector3>();
    private List<GameObject> drawnLights = new List<GameObject>(); // also record object
    private bool isRecording;
    //makes list public
    public IReadOnlyList<Vector3> RecordedPositions => recordedPositions;

    private bool drawing;
    private Vector3 lastPosition;

    public void Drawing() // make sure everything set
    {
        if (LightObject == null || wandTip == null)
        {
            Debug.LogError("Assigns Variables for wand", this);
            return;
        }
        drawing = true;
        CreateLight(wandTip.position);
    }

    private void CreateLight(Vector3 position) //get pos and create copy of object
    {
        lastPosition = position;
        GameObject light = Instantiate(LightObject, lastPosition, Quaternion.identity);
        drawnLights.Add(light); //saves into list because its now a variable

        if (isRecording)
        {
            recordedPositions.Add(position);
        }
    }

    private void Update()
    {
        if (!drawing)
            return;
        // distance check for wand tip and light to calculate next light position
        Vector3 tipPosition = wandTip.position; 
        while (Vector3.Distance(lastPosition, tipPosition) >= spacing)
        {
            Vector3 nextPosition = Vector3.MoveTowards(lastPosition, tipPosition, spacing);
            // compare check to stop looping
            if (nextPosition.x == lastPosition.x && nextPosition.y == lastPosition.y && nextPosition.z == lastPosition.z)
            {
                StopDrawing();
                return;
            }

            CreateLight(nextPosition);
        }
    }

    public void StopDrawing() // stop drawing 
    {
        drawing = false;
    }

    private void OnDisable()
    {
        StopDrawing();
    }

    public void StartRecording() // intialize list and record
    {
        recordedPositions.Clear();
        isRecording = true;
    }

    public void StopRecording() // stop recording
    {
        isRecording = false;
        // print the recorded positions
        Debug.Log(recordedPositions.Count);
        for (int i = 0; i < recordedPositions.Count; i++)
        {
            Debug.Log(recordedPositions[i]);
        }
    }

    public void DeleteLights() //delete the lights
    {
        StopDrawing();

        for (int i = 0; i < drawnLights.Count; i++)
        {
            Destroy(drawnLights[i]);
        }
        drawnLights.Clear();
    }
}
