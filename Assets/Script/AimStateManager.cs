using System.Collections;
using System.Collections.Generic;
using UnityEngine;
// using Cinemachine;

public class AimStateManager : MonoBehaviour
{
    // public Cinemachine.AxisState xAxis, yAxis;
    [SerializeField] float mouseSensitivity = 1;
    [SerializeField] Transform camFollowPos;
    float xAxis, yAxis;

    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        xAxis += Input.GetAxisRaw("Mouse X") * mouseSensitivity;
        yAxis -= Input.GetAxisRaw("Mouse Y") * mouseSensitivity;
        yAxis = Mathf.Clamp(yAxis, -80, 80);
    }

    private void LateUpdate()
    {
        camFollowPos.localEulerAngles = new Vector3(yAxis, camFollowPos.localEulerAngles.y, camFollowPos.localEulerAngles.z);
        transform.eulerAngles = new Vector3(transform.eulerAngles.x, xAxis, transform.eulerAngles.z);
    }
}
