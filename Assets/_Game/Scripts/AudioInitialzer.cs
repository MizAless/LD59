using System;
using UnityEngine;

public class AudioInitialzer : MonoBehaviour
{
    [SerializeField] private AudioClip _hitSound;
    [SerializeField] private AudioClip _hitImpactSound;
    [SerializeField] private AudioClip _music;
    [SerializeField] private AudioClip _rocksFalling;
    [SerializeField] private AudioClip _onPlayerHit;

    private void Start()
    {
        AudioManager.AddSound("hit", _hitSound);
        AudioManager.AddSound("hitImpact", _hitImpactSound);
        AudioManager.AddSound("music", _music);
        AudioManager.AddSound("rocksFalling", _rocksFalling);
        AudioManager.AddSound("hitOnPlayer", _onPlayerHit);
        
        if (!AudioManager.IsMusicPlaying())
            AudioManager.PlayMusic("music");
    }
}