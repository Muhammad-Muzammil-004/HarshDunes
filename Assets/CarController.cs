using UnityEngine;

public class CarController : MonoBehaviour
{
    public float speed = 5f;        // forward speed
    public float fuel = 50f;        // fuel amount
    public bool isRunning = false; // engine state

    private float moveSpeed = 0f;
    public float turnSpeed = 100f;  // rotation speed

    void Update()
    {
        // Start Engine
        if (Input.GetKeyDown(KeyCode.Space))
        {
            isRunning = true;
            Debug.Log("Car engine started!");
        }

        // Accelerate Forward
        if (isRunning && fuel > 0 && Input.GetKey(KeyCode.W))
        {
            moveSpeed = speed;
            fuel -= Time.deltaTime * 2f; // fuel consumption
            transform.Translate(Vector3.forward * moveSpeed * Time.deltaTime);
            Debug.Log("Car is moving. Fuel: " + fuel.ToString("F1"));

            if (fuel < 10f)
                Debug.LogWarning("Low Fuel!");
        }

        // Brake (stop)
        if (Input.GetKeyDown(KeyCode.S))
        {
            moveSpeed = 0f;
            Debug.Log("Car stopped.");
        }

        // Steering Left/Right
        if (isRunning && fuel > 0 && moveSpeed > 0)
        {
            float turn = 0f;

            if (Input.GetKey(KeyCode.A))
                turn = -1f; // left
            if (Input.GetKey(KeyCode.D))
                turn = 1f;  // right

            transform.Rotate(Vector3.up * turn * turnSpeed * Time.deltaTime);
        }

        // Honk
        if (Input.GetKeyDown(KeyCode.H))
        {
            Debug.Log("Beep Beep!");
        }

        // Extra: Increase Speed
        if (Input.GetKeyDown(KeyCode.N))
        {
            speed += 2f;
            Debug.Log("Speed increased! New speed: " + speed);
        }

        // Out of Fuel
        if (fuel <= 0)
        {
            fuel = 0;
            moveSpeed = 0;
            Debug.LogError("Out of fuel! Car cannot move.");
        }
    }
}