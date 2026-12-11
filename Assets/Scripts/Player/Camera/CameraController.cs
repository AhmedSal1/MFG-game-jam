using System;
using DG.Tweening;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    //Rotation and look
    [SerializeField] Transform orientation;
    [SerializeField] Camera cam;
    [SerializeField] private float sensMultiplier = 0.05f;

    private float xRotation;
    private float sensitivity = 50f;
    private float desiredX;

    void Update()
    {
        Look();
    }


    private void Look() {
        if(Time.timeScale == 0) return;
        float mouseX = InputManger.Mouse.x * sensitivity * Time.fixedDeltaTime * sensMultiplier;
        float mouseY = InputManger.Mouse.y * sensitivity * Time.fixedDeltaTime * sensMultiplier;

        Vector3 rot = transform.localRotation.eulerAngles;
        desiredX = rot.y + mouseX;
        
        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);

        transform.localRotation = Quaternion.Euler(xRotation, desiredX, 0);
        orientation.transform.localRotation = Quaternion.Euler(0, desiredX, 0);
    }

    public void DoTilt(float zTilt)
    {
        cam.transform.DOLocalRotate(new Vector3(0,0,zTilt),0.25f);
    }
    public void DoFov(float fov)
    {
        cam.DOFieldOfView(cam.fieldOfView + fov,0.05f);
    }
    public void LookToDirection(Vector3 worldDir)
    {
        Vector3 dir = transform.parent != null ? transform.parent.InverseTransformDirection(worldDir) : worldDir;

        dir.Normalize();

        desiredX = Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg;
        transform.localRotation = Quaternion.Euler(xRotation, desiredX, 0f);
        orientation.localRotation = Quaternion.Euler(0f, desiredX, 0f);

        cam.transform.DOKill();
        cam.transform.localRotation = Quaternion.identity;
    }
}
