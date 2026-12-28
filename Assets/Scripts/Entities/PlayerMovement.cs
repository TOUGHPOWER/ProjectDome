using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    // Movement speed in units per second
    [SerializeField] float baseSpeed;

    // Multiplies baseSpeed (for example from perks). 1 = normal speed
    [SerializeField] float speedMultiplier;

    // The player's Rigidbody2D, used to move with physics
    [SerializeField] Rigidbody2D playerRb;

    // Finds the player's Rigidbody2D
    void Start()
    {
        playerRb = GetComponent<Rigidbody2D>();
    }

    // Physics movement runs in FixedUpdate
    private void FixedUpdate()
    {
        MovePlayer();
    }

    // Moves the player from the keyboard/controller input
    private void MovePlayer()
    {
        // Normalized so moving diagonally isn't faster than straight
        Vector2 input = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical")).normalized;

        // Velocity is already per second, so no Time.deltaTime here
        playerRb.linearVelocity = input * baseSpeed * speedMultiplier;
    }


}
