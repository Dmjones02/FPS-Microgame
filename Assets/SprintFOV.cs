using UnityEngine;

public class SprintFOV : MonoBehaviour
{
    public float normalFOV = 60f;
    public float sprintFOV = 75f;
    public float transitionSpeed = 8f;

    private Camera cam;

    void Start()
    {
        cam = GetComponent<Camera>();
        normalFOV = cam.fieldOfView;
    }

    void Update()
    {
        if (Input.GetKey(KeyCode.LeftShift))
        {
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, sprintFOV, Time.deltaTime * transitionSpeed);
        }
        else
        {
            cam.fieldOfView = Mathf.Lerp(cam.fieldOfView, normalFOV, Time.deltaTime * transitionSpeed);
        }
    }
}
