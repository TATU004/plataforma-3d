using UnityEngine;

public class Platform : MonoBehaviour
{
    public Transform platform;
    public Transform PointA;
    public Transform PointB;
    public float speed = 1.0f;

    private Vector3 target;
    void Start()
    {
        target = PointB.position;
    }

    // Update is called once per frame
    void Update()
    {
        platform.position = Vector3.MoveTowards(platform.position, target, speed * Time.deltaTime);
        if (platform.position == target)
        {
            target = target == PointB.position ? PointA.position : PointB.position;
        }
    }
}
