using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerHealth : MonoBehaviour
{
    [SerializeField] private ParticleSystem _OnPlayerHitVFX;
    [SerializeField] private int _hp;
    [SerializeField] private float _damageToPlayerCooldown;
    [SerializeField] private Image _fadeImage;
    
    [SerializeField] private TMP_Text _hpText;
     
    private int _currentHealth;

    private void Start()
    {
        _currentHealth = _hp;
        SetText();
        StartCoroutine(StartDamagingPlayer());
    }
    
    private IEnumerator StartDamagingPlayer()
    {
        while (_currentHealth > 0)
        {
            yield return new WaitForSeconds(_damageToPlayerCooldown);
            yield return TakeDamage();
        }
        
        _fadeImage.DOFade(1f, 1f);
        yield return new WaitForSeconds(1);
        
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    private IEnumerator TakeDamage()
    {
        _currentHealth--;
        SetText();
        Camera.main.transform.DOShakePosition(0.2f, vibrato: 100, strength: 1f);
        _OnPlayerHitVFX.Play();
        AudioManager.PlaySFXRandomPitch("hitOnPlayer");
        AudioManager.PlaySFXRandomPitch("rocksFalling");
        yield return null;
    }

    private void SetText()
    {
        _hpText.text = _currentHealth.ToString();
    }
}