using System;
using TMPro;
using UnityEngine;

public class Health : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;

    [SerializeField] private int _startHP = 5;
    
    private int value;

    public event Action OnDead;

    private void Start()
    {
        value = _startHP;
        SetText();
    }

    public void TakeDamage(int damage)
    {
        if (damage < 0)
        {
            Debug.LogError("You don't have enough damage!");
            return;
        }
        
        value -= damage;
        
        if (value <= 0)
        {
            OnDead?.Invoke();   
            value = 0;
        }

        SetText();
    }
    
    private void SetText()
    {
        _text.text = value.ToString();
    }

}