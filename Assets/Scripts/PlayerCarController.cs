using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;  // ✅ Needed for Pointer events

public class PlayerCarController : MonoBehaviour
{
    [Header("Wheels Collider")]
    public WheelCollider frontLeftWheelCollider;
    public WheelCollider frontRightWheelCollider;
    public WheelCollider backLeftWheelCollider;
    public WheelCollider backRightWheelCollider;

    [Header("Wheel Transform (Meshes)")]
    public Transform frontLeftWheelTransform;
    public Transform frontRightWheelTransform;
    public Transform backLeftWheelTransform;
    public Transform backRightWheelTransform;

    [Header("Car Engine")]
    public float accelerationForce = 300f;
    public float brakingForce = 3000f;
    private float currentAcceleration = 0f;
    private float currentBrakeForce = 0f;

    [Header("Car Steering")]
    public float steeringAngle = 35f;
    private float currentSteerAngle = 0f;

    [Header("UI Controls")]
    public GameObject brakeButton; // ✅ Assign Brake Button GameObject in Inspector

    [Header("Car Sounds")]
    public AudioSource audioSource;
    public AudioClip accelerationSound;
    public AudioClip slowAccelerationSound;
    public AudioClip stopSound;

    private void Start()
    {
        // ✅ Add PointerDown & PointerUp for braking
        if (brakeButton != null)
        {
            EventTrigger trigger = brakeButton.AddComponent<EventTrigger>();

            // Press = Start braking
            EventTrigger.Entry pointerDown = new EventTrigger.Entry();
            pointerDown.eventID = EventTriggerType.PointerDown;
            pointerDown.callback.AddListener((data) => { StartBraking(); });
            trigger.triggers.Add(pointerDown);

            // Release = Stop braking
            EventTrigger.Entry pointerUp = new EventTrigger.Entry();
            pointerUp.eventID = EventTriggerType.PointerUp;
            pointerUp.callback.AddListener((data) => { StopBraking(); });
            trigger.triggers.Add(pointerUp);
        }
    }

    private void FixedUpdate()
    {
        HandleMotor();
        HandleSteering();
        UpdateWheels();
        HandleEngineSound();
    }

    private void HandleMotor()
    {
        // ✅ Using SimpleInput for acceleration
        float verticalInput = SimpleInput.GetAxis("Vertical");
        currentAcceleration = accelerationForce * verticalInput;

        // Apply motor torque only to rear wheels
        backLeftWheelCollider.motorTorque = currentAcceleration;
        backRightWheelCollider.motorTorque = currentAcceleration;

        ApplyBraking();
    }

    public void StartBraking()
    {
        currentBrakeForce = brakingForce;
    }

    public void StopBraking()
    {
        currentBrakeForce = 0f;
    }

    private void ApplyBraking()
    {
        frontLeftWheelCollider.brakeTorque = currentBrakeForce;
        frontRightWheelCollider.brakeTorque = currentBrakeForce;
        backLeftWheelCollider.brakeTorque = currentBrakeForce;
        backRightWheelCollider.brakeTorque = currentBrakeForce;
    }

    private void HandleSteering()
    {
        float horizontalInput = SimpleInput.GetAxis("Horizontal");
        currentSteerAngle = steeringAngle * horizontalInput;

        // Only front wheels steer
        frontLeftWheelCollider.steerAngle = currentSteerAngle;
        frontRightWheelCollider.steerAngle = currentSteerAngle;
    }

    private void UpdateWheels()
    {
        UpdateSingleWheel(frontLeftWheelCollider, frontLeftWheelTransform);
        UpdateSingleWheel(frontRightWheelCollider, frontRightWheelTransform);
        UpdateSingleWheel(backLeftWheelCollider, backLeftWheelTransform);
        UpdateSingleWheel(backRightWheelCollider, backRightWheelTransform);
    }

    private void UpdateSingleWheel(WheelCollider wheelCollider, Transform wheelTransform)
    {
        Vector3 pos;
        Quaternion rot;
        wheelCollider.GetWorldPose(out pos, out rot);
        wheelTransform.position = pos;
        wheelTransform.rotation = rot;
    }

    // ✅ Engine Sound Logic
    private void HandleEngineSound()
    {
        float verticalInput = SimpleInput.GetAxis("Vertical");

        if (verticalInput > 0.5f) // strong acceleration
        {
            PlaySound(accelerationSound);
        }
        else if (verticalInput > 0.1f) // light acceleration / slow move
        {
            PlaySound(slowAccelerationSound);
        }
        else if (verticalInput <= 0.1f) // idle / stopped
        {
            PlaySound(stopSound);
        }
    }

    private void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            if (audioSource.clip != clip)
            {
                audioSource.clip = clip;
                audioSource.loop = true;
                audioSource.Play();
            }
        }
    }
}
