using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallLayerCheck : MonoBehaviour {

    public LayerMask layerMask;
    public float wallCheckDistance;
    public bool isWallCheck { get; private set; }
    public Player player;


    public void Update() {
        isWallCheck = Physics2D.Raycast(transform.position, Vector3.right * player.facingDirection, wallCheckDistance, layerMask);
    }


    private void OnDrawGizmos() {
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.right * wallCheckDistance * player.facingDirection);
    }
}
