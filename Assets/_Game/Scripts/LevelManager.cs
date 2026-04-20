using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] private Health _currentEnemyHealth;

    private void Start()
    {
        _currentEnemyHealth.OnDead += OnEnemyDead;
    }

    private void OnEnemyDead()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }
}