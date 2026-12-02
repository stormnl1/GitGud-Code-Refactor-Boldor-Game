using UnityEngine;
using TMPro;
using System;

public class Speedometer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Rigidbody player;
    [SerializeField] private TextMeshProUGUI speedText;
    [SerializeField] private GameObject speedArrowRotationPoint;
    [Space]
    [Header("Settings")]
    [SerializeField] private int rotationSmoothness; // How smoothly the Speed Arrow Rotates
    [SerializeField] private float rotationOffset = 1.2f; // The higher this value the more the arrow rotates  

    private float Speed;
    private float Rotation;
    private Quaternion startingRotation;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        startingRotation = speedArrowRotationPoint.transform.localRotation;
    }

    // Update is called once per frame
    void Update()
    {
        SpeedText();
        SpeedArrowRotation();
    }

    private void SpeedText()
    {
        Speed = player.linearVelocity.magnitude * 3.6f; // gets players velocity multiplied by 3.6 to convert to km/h
        int _speed = Convert.ToInt32(Speed); //converts Speed to int
        speedText.text = _speed.ToString() + "km/h"; 
    }

    private void SpeedArrowRotation() // Rotates the speed arrow smoothly with linear interpolation and stops at a maximum rotation value
    {
        float targetRotation = -Mathf.Clamp(Speed * rotationOffset, 0f, 180f); 
        Rotation = Mathf.Lerp(Rotation, targetRotation, rotationSmoothness * Time.deltaTime);
        speedArrowRotationPoint.transform.localRotation = startingRotation * Quaternion.Euler(0f, 0f, Rotation);
    }
}
