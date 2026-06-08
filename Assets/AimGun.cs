using UnityEngine;

public class aimCrosshair : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // get position of mouse
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        // calculate direction from crosshair to mouse
        Vector3 direction = mousePos - transform.position;
        // calculate angle in degrees and rotate crosshair
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        // subtract 90 degrees if the crosshair sprite points up by default
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }
}
