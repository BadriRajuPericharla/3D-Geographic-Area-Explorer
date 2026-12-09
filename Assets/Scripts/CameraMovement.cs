
using Cinemachine;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float moveSpeed = 10f;
    public float dragSpeed = 0.02f;
    public CinemachineVirtualCamera virtualCamera;
    public float zoomSpeed = 10f;
    private Vector3 lastMousePosition;
    public float minX = -50f;
    public float maxX = 50f;
    public float minZ = -50f;
    public float maxZ = 50f;

    void Update()
    {
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");
        transform.Translate(new Vector3(x, 0, z) * moveSpeed * Time.deltaTime, Space.World);

        if (Input.GetMouseButtonDown(0))
        {
            lastMousePosition = Input.mousePosition;
        }
        if (Input.GetMouseButton(0))
        {
            Vector3 difference = Input.mousePosition - lastMousePosition;
            transform.position -= new Vector3(difference.x, 0, difference.y) * dragSpeed;
            lastMousePosition = Input.mousePosition;
        }
        if (Input.touchCount == 1)
        {
            Touch touch = Input.GetTouch(0);
            if (touch.phase == TouchPhase.Moved)
            {
                Vector2 difference = touch.deltaPosition;
                transform.position -= new Vector3(difference.x, 0, difference.y) * dragSpeed;
            }
        }
        HandleBoundaries();
        HandleZoom();
    }

    void HandleZoom()
    {
        if (Input.touchCount == 2)
        {
            Touch touch1 = Input.GetTouch(0);
            Touch touch2 = Input.GetTouch(1);
            Vector2 previousPos1 = touch1.position - touch1.deltaPosition;
            Vector2 previousPos2 = touch2.position - touch2.deltaPosition;
            float previousDistance = Vector2.Distance(previousPos1, previousPos2);
            float currentDistance = Vector2.Distance(touch1.position, touch2.position);
            float difference = currentDistance - previousDistance;
            virtualCamera.m_Lens.FieldOfView -= difference * zoomSpeed * 0.01f;
            virtualCamera.m_Lens.FieldOfView = Mathf.Clamp(virtualCamera.m_Lens.FieldOfView, 30f, 70f);
        }
        else
        {
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            virtualCamera.m_Lens.FieldOfView -= scroll * zoomSpeed;
            virtualCamera.m_Lens.FieldOfView = Mathf.Clamp(virtualCamera.m_Lens.FieldOfView, 30f, 70f);
        }
    }
    void HandleBoundaries()
    {
        float x = Mathf.Clamp(transform.position.x, minX, maxX);
        float z = Mathf.Clamp(transform.position.z, minZ, maxZ);
        transform.position = new Vector3(x, transform.position.y, z);
    }
        
}
