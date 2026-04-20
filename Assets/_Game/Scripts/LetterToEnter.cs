using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class LetterToEnter : MonoBehaviour
{
    [SerializeField] private TMP_Text _text;
    
    [SerializeField] private MorseCodeInput _morseCodeInput;

    List<char> _symbols;
    
    private void Awake()
    {
        _symbols = _morseCodeInput.Letters;
        
        _morseCodeInput.RightLetterEntered += OnRightLetterEntered;
    }

    private void Start()
    {
        SetRandomLetter();
    }

    private const string ENTER = "Enter: ";

    public string Value { get; private set; }

    public void SetLetter(string letter)
    {
        _text.text = ENTER + letter;
    }
    
    private void SetRandomLetter()
    {
        var randIndex = UnityEngine.Random.Range(0, _symbols.Count);
        string newLetter = new string(_symbols[randIndex], 1);

        Value = newLetter;
        SetLetter(Value);
    }

    private void OnRightLetterEntered()
    {
        SetRandomLetter();
    }
}
