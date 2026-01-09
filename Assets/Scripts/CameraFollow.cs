using UnityEngine;

public class CameraFollow : MonoBehaviour
{
  
    public Transform target;

    [Range(0.01f, 1f)]
    public float smoothSpeed = 0.125f;


    public Vector3 offset;

    private void LateUpdate()
    {
     
        if (target == null)
        {
            Debug.LogWarning("CameraFollow: No se ha asignado un 'target'. Asigna tu personaje.");
            return;
        }

    
        Vector3 desiredPosition = target.position + offset;

   
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);

  
        transform.position = new Vector3(smoothedPosition.x, smoothedPosition.y, transform.position.z);
    }
}