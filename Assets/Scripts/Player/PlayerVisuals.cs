using System;
using UnityEngine;

public class PlayerVisuals : MonoBehaviour
{
    [Header("Referencia")]
    [SerializeField] private PlayerShooter playerShooter;
    [SerializeField] private SpriteRenderer playerSprite;

    private void Update()
    {
        HandleSpriteDirection(playerShooter.getLastAimDirection());
    }

    private void HandleSpriteDirection(Vector2 actualDirection)
    {
        
        if(playerShooter == null) return;
        if(playerSprite == null) return;

        if (playerShooter.getLastAimDirection() == Vector2.right)
        {
            playerSprite.flipX = false;
        }
        else if (playerShooter.getLastAimDirection() == Vector2.left)
        {
            playerSprite.flipX = true;
        }
    }
}
