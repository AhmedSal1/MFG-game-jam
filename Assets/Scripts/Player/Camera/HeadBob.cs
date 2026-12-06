using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Headbob : MonoBehaviour
{
    [Header("Configuration")]
    [SerializeField] private bool _enable = true;

    [SerializeField, Range(0, 0.1f)] private float _Amplitude = 0.015f;
    [SerializeField, Range(0, 30)] private float _frequency = 10.0f;
    [SerializeField] private Transform _camera = null; 
    [SerializeField] private Transform _cameraHolder = null;

    [SerializeField] PlayerMovement playerMovement;
    private float _toggleSpeed = 0.2f;
    private Vector3 _startPos;

    private void Awake()
    {
        _startPos = _camera.localPosition;
    }

    void Update()
    {
        if (!_enable) return;

        CheckMotion();
        ResetPosition();
        //_camera.LookAt(FocusTarget());
    }
    private Vector3 FootStepMotion()
    {
        Vector3 pos = Vector3.zero;
        pos.y += Mathf.Sin(Time.time * _frequency) * _Amplitude;
        pos.x += Mathf.Cos(Time.time * _frequency / 2) * _Amplitude;
        return pos;
    }
    private void CheckMotion()
    {
        Vector3 PlayerInput = InputManger.Movement;
        if (!playerMovement.grounded) return;
        if (PlayerInput.magnitude < _toggleSpeed) return;

        PlayMotion(FootStepMotion());
    }
    private void PlayMotion(Vector3 motion)
    {
        _camera.localPosition += motion;

        // small roll based on the horizontal bob, instead of LookAt
        float tilt = motion.x * 50f; // tune multiplier to taste
        _camera.localRotation = Quaternion.Euler(0, 0, -tilt);
    }

    private Vector3 FocusTarget()
    {
        Vector3 pos = new Vector3(transform.position.x, transform.position.y + _cameraHolder.localPosition.y, transform.position.z);
        pos += _cameraHolder.forward * 15.0f;
        return pos;
    }
    private void ResetPosition()
    {
        if (_camera.localPosition == _startPos) return;
        _camera.localPosition = Vector3.Lerp(_camera.localPosition, _startPos, 1 * Time.deltaTime);
    }
}