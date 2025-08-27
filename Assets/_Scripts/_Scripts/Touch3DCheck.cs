using UnityEngine;

public class Touch3DCheck : MonoBehaviour
{
    void Update()
    {
        // Works for both mobile touch and mouse click
        if (Input.GetMouseButtonDown(0)) // 0 = left mouse button or first touch
        {
            // Convert screen position to a ray
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            // Check if the ray hits something
            if (Physics.Raycast(ray, out hit))
            {
                // hit.collider is the object we touched
                Debug.Log("Touched object: " + hit.collider.name);

                // Example: check if it's a specific model
                if (hit.collider.GetComponent<Dice>() != null)
                {
                    hit.collider.GetComponent<Dice>().SelectDice();
                }
            }
        }
    }
}
