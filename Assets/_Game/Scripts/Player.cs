using System.Collections;
using DG.Tweening;
using UnityEngine;

public class Player : MonoBehaviour
{
    [SerializeField] private MorseCodeInput _morseCodeInput;
    [SerializeField] private Health _currentEnemyHeath;
    [SerializeField] private int _currentDamage;

    [SerializeField] private ParticleSystem _attackVFX;

    private void Awake()
    {
        _morseCodeInput.RightLetterEntered += OnRightLetterEntered;
    }

    private void OnRightLetterEntered()
    {
        StartCoroutine(Attack());
    }
    
    private IEnumerator Attack()
    {
        transform.DOPunchPosition(transform.right * 2, 0.2f);
        
        _attackVFX.Play();
        AudioManager.PlaySFXRandomPitch("hit");
        yield return new WaitForSeconds(0.4f);
        _currentEnemyHeath.transform.DOShakePosition(0.4f, strength: 1, vibrato: 100);
        yield return new WaitForSeconds(0.4f);
        AudioManager.PlaySFXRandomPitch("hitImpact");
        _currentEnemyHeath.TakeDamage(_currentDamage);
    }
}