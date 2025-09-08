using UnityEngine;
using UnityEngine.InputSystem;

public class DirectDeviceInput : MonoBehaviour
{
    [SerializeField] private float speed;

    void Update()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null) return;

        // if (keyboard.leftArrowKey.isPressed)
        // {
        //     transform.position -= new Vector3(speed * Time.deltaTime,0,0);
        // }

        // if (keyboard.rightArrowKey.isPressed)
        // {

        //     transform.position += new Vector3(speed * Time.deltaTime, 0, 0);
        // }

        float movement = 0;

        if (keyboard.rightArrowKey.isPressed)
        {
            movement += 1;
        }

        if (keyboard.leftArrowKey.isPressed)
        {
            movement -= 1;
        }

        transform.position += Vector3.right * movement * speed * Time.deltaTime;
    }
}