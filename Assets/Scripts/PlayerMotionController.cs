using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections;

public class PlayerMotionController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] float torqueForce = 8f;
    [SerializeField] float moveForce = 5f;
    [SerializeField] float maxAngularVelocity = 300f;
    [Header("Checkpoint Boost")]
    [SerializeField] float boostMultiplier = 5f;
    [SerializeField] float boostDuration = 2f;
    Rigidbody2D rb;
    float previousRotation;
    float totalRotation;
    float baseMoveForce;
    Coroutine boostCoroutine;
    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.angularVelocity = 0f;
        baseMoveForce = moveForce;
    }
    void Update()
    {
        CalculateFlips();
    }
    void FixedUpdate()
    {
        HandleMovement();
    }
    void HandleMovement()
    {
        var keyboard = Keyboard.current;
        if (keyboard == null) return;
        if (keyboard.aKey.isPressed) rb.AddTorque(torqueForce);
        if (keyboard.dKey.isPressed) rb.AddTorque(-torqueForce);
        rb.angularVelocity = Mathf.Clamp(
            rb.angularVelocity,
            -maxAngularVelocity,
            maxAngularVelocity
        );
        if (keyboard.wKey.isPressed) rb.AddForce(transform.up * moveForce);
        else if (keyboard.sKey.isPressed) rb.linearVelocity *= 0.90f;
        else rb.linearVelocity *= 0.98f;
    }

    void CalculateFlips()
    {
        float currentRotation = transform.rotation.eulerAngles.z;
        totalRotation += Mathf.DeltaAngle(previousRotation, currentRotation);
        if (Mathf.Abs(totalRotation) >= 340f)
        {
            totalRotation = 0f;
            Debug.Log("Flip!");
        }
        previousRotation = currentRotation;
    }
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("CheckPoint"))
        {
            Debug.Log("Detected");
            if (boostCoroutine != null) StopCoroutine(boostCoroutine);
            boostCoroutine = StartCoroutine(SpeedBoost());
        }
    }
    IEnumerator SpeedBoost()
    {
        moveForce = baseMoveForce * boostMultiplier;
        yield return new WaitForSeconds(boostDuration);
        moveForce = baseMoveForce;
    }
}