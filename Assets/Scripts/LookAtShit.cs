using UnityEditor;
using UnityEngine;

public class LookAtShit : MonoBehaviour
{
    private Camera cameraa;
    void Start()
    {
        cameraa = Camera.main;
    }
    void Update()
    {
        Vector3 screenMousePosition = Input.mousePosition;
        Vector3 worldMousePosition = cameraa.WorldToScreenPoint(screenMousePosition);
        transform.LookAt(worldMousePosition);
    }
}
