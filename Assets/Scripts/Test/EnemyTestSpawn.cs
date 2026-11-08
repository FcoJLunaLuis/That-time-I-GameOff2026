using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class EnemyTestSpawn : MonoBehaviour
{
    [Header("Prefabs de enemigos")]
    [SerializeField] private Enemy grayEnemyPrefab;
    [SerializeField] private Enemy yellowEnemyPrefab;
    [SerializeField] private Enemy redEnemyPrefab;
    [Header("Punto de spawn")]
    [SerializeField] private Transform spawnPoint;

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.numpad1Key.wasPressedThisFrame || Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            Enemy newEnemy = Instantiate(grayEnemyPrefab, spawnPoint.position,Quaternion.identity);       
        }
        if (Keyboard.current.numpad2Key.wasPressedThisFrame || Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            Enemy newEnemy = Instantiate(yellowEnemyPrefab, spawnPoint.position,Quaternion.identity);       
        }
        if (Keyboard.current.numpad3Key.wasPressedThisFrame || Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            Enemy newEnemy = Instantiate(redEnemyPrefab, spawnPoint.position,Quaternion.identity);       
        }
    }
}
