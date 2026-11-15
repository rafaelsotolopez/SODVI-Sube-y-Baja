
using UnityEngine;

public class BackgroundScroller : MonoBehaviour
{
    private SpriteRenderer firstSegment;
    private SpriteRenderer secondSegment;
    private WorldScrollController worldScrollController;
    private Camera targetCamera;


    private void Awake()
    {
        SpriteRenderer[] backgroundSegments = GetComponentsInChildren<SpriteRenderer>();

        firstSegment = backgroundSegments[0];
        secondSegment = backgroundSegments[1];

        worldScrollController = FindAnyObjectByType<WorldScrollController>();

        targetCamera = Camera.main;
    }


    private void Update()
    {
        float movement = worldScrollController.WorldSpeed * Time.deltaTime;

        firstSegment.transform.position += Vector3.left * movement;
        secondSegment.transform.position += Vector3.left * movement;

        RecycleSegment(firstSegment, secondSegment);
        RecycleSegment(secondSegment, firstSegment);
    }

    private void RecycleSegment(SpriteRenderer segment, SpriteRenderer otherSegment)
    {
        float cameraLeftEdge = targetCamera.transform.position.x - targetCamera.orthographicSize * targetCamera.aspect;

        if (segment.bounds.max.x <= cameraLeftEdge)
        {
            Vector3 newPosition = segment.transform.position;

            newPosition.x = otherSegment.bounds.max.x + segment.bounds.extents.x;

            segment.transform.position = newPosition;
        }
    }
}
