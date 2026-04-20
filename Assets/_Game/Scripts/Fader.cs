using System;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Fader : MonoBehaviour
{
    [SerializeField] private Image _fadeImage;
    
    private void Start()
    {
        _fadeImage.gameObject.SetActive(true);
        _fadeImage.DOFade(0, 0.5f);
    }
}