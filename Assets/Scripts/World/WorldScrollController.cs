using UnityEngine;

public class WorldScrollController : MonoBehaviour
{
    private float worldSpeed = 5f;

    public float WorldSpeed => worldSpeed;

    public void SetWorldSpeed(float newSpeed)
    {
        worldSpeed = Mathf.Max(0f, newSpeed);
    }

    private void Update()
    {
        transform.position += Vector3.left * worldSpeed * Time.deltaTime;
    }
}
