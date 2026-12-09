
using UnityEngine;

public class physicsDragAndDrop : MonoBehaviour
{
    [Header("settings")]
    public float frequency = 5f;
    public float dampingRatio = 0.8f;
    public float breakForce = 1000f;

    private Camera mainCamera;
    private Rigidbody2D mouseBody;
    private Rigidbody2D draggedBody;
    private SpringJoint2D currentJoint;

    private Vector2 mouseWorldPosition;

    void Awake()
    {
        mainCamera = Camera.main;

        GameObject mouseObject = new GameObject("mouse");

        mouseBody = mouseObject.AddComponent<Rigidbody2D>();
        mouseBody.bodyType = RigidbodyType2D.Kinematic;
        mouseBody.gravityScale = 0f;
    }

    void Update()
    {
        Vector3 mousePosition = mainCamera.ScreenToWorldPoint(
            Input.mousePosition
        );

        mouseWorldPosition = new Vector2(
            mousePosition.x,
            mousePosition.y
        );

        if (Input.GetMouseButtonDown(0))
        {
            StartDragging();
        }

        if (Input.GetMouseButtonUp(0))
        {
            StopDragging();
        }
    }

    void FixedUpdate()
    {
        if (mouseBody != null)
        {
            mouseBody.MovePosition(mouseWorldPosition);
        }
    }

    void StartDragging()
    {
        Vector2 mousePosition = mouseWorldPosition;

        RaycastHit2D hit = Physics2D.Raycast(
            mousePosition,
            Vector2.zero
        );

        if (hit.collider == null)
            return;

        draggedBody = hit.collider.attachedRigidbody;

        if (draggedBody == null)
            return;

        if (draggedBody.bodyType != RigidbodyType2D.Dynamic)
            return;

        currentJoint = draggedBody.gameObject.AddComponent<SpringJoint2D>();

        currentJoint.autoConfigureConnectedAnchor = false;
        currentJoint.connectedBody = mouseBody;

        currentJoint.anchor =
            draggedBody.transform.InverseTransformPoint(mousePosition);

        currentJoint.connectedAnchor = Vector2.zero;

        currentJoint.autoConfigureDistance = false;
        currentJoint.distance = 0f;

        currentJoint.frequency = frequency;
        currentJoint.dampingRatio = dampingRatio;

        currentJoint.breakForce = breakForce;
    }

    void StopDragging()
    {
        if (currentJoint != null)
        {
            Destroy(currentJoint);
        }

        currentJoint = null;
        draggedBody = null;
    }
}


