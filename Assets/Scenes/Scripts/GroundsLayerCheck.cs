using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroundsLayerCheck : MonoBehaviour {

    public float groundDistance;
    public LayerMask groundMask;

    public bool isGrounded { get; private set; }

    void Update() {
        CheckCollisionGround();
    }

    public void CheckCollisionGround() {
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundDistance, groundMask);
    }

    void OnDrawGizmos() {
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.down * groundDistance);
    }
}
