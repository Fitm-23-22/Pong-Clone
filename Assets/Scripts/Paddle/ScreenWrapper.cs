using UnityEngine;

public class ScreenWrapper : MonoBehaviour
{
    public float limitX = 9f;

    void Update()
    {
        Vector3 position = transform.position;

        if (position.x > limitX)
        {
            position.x = -limitX;
        }
        else if (position.x < -limitX)
        {
            position.x = limitX;
        }

        transform.position = position;
    }
}