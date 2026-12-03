using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMove : MonoBehaviour

{
    [SerializeField] float mousesensivity = 1f;
    private float mouseX = 0;
    private float mouseY = 0;
    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

    }

    // Update is called once per frame
    void Update()
    {
        mouseX += Input.GetAxis("Mouse X") * mousesensivity;
        mouseY -= Input.GetAxis("Mouse Y") * mousesensivity;
        mouseY = Mathf.Clamp(mouseY, -45, 45);


        transform.rotation = Quaternion.Euler(mouseY, mouseX, 0);
    }
}
