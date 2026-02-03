using UnityEngine;

public class FollowWayPoint : MonoBehaviour
{
    public GameObject[] waypoints;
    public int currentWaypoint = 0;

    public float speed = 5.0f;
    public float rotSpeed = 2.0f;

     void Update()
    {
        if (waypoints.Length == 0) return;

        if (Vector3.Distance(waypoints[currentWaypoint].transform.position, transform.position) < 1.0f)
        {
            currentWaypoint++;
            if (currentWaypoint >= waypoints.Length)
            {
                currentWaypoint = 0;
            }
        }

        
        Vector3 direction = waypoints[currentWaypoint].transform.position - transform.position;
        Quaternion lookRotation = Quaternion.LookRotation(direction);


        transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * rotSpeed);

    
        transform.Translate(0, 0, speed * Time.deltaTime);
    }

}
