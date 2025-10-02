using UnityEngine;

public class CameraFollow : MonoBehaviour
{
     public Transform target;   // The player
     public Vector3 offset;     // Optional offset

     void LateUpdate()
     {
          if (target != null)
          {
               transform.position = new Vector3(
                   target.position.x + offset.x,
                   target.position.y + offset.y,
                   transform.position.z  // keep camera's Z
               );
          }
     }
}
