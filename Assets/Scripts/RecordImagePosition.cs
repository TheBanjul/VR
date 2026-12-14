using UnityEngine;

public class RecordImagePosition : MonoBehaviour
{
    [SerializeField] private GameObject On;
    [SerializeField] private GameObject Off;

    [SerializeField] private LightTrail lightTrail;

    public void NotRecording()
    {
        On.SetActive(false);
        Off.SetActive(true);
        lightTrail.StopRecording();
    }

    public void Recording()
    {
        Off.SetActive(false);
        On.SetActive(true);
        lightTrail.StartRecording();
    }
}
