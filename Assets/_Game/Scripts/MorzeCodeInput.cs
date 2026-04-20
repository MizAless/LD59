using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using TMPro;

public class MorseCodeInput : MonoBehaviour
{
    [SerializeField] private LetterToEnter _letterToEnter;
    [SerializeField] private PsychedelicMorseSound _morseSound;
    
    [Header("UI Reference")]
    [SerializeField] private TMP_Text morseOutputText; 
    [SerializeField] private TMP_Text decodedText; 
    
    [Header("Timing Settings (seconds)")]
    [SerializeField] private float shortPressThreshold = 0.2f; 
    [SerializeField] private float letterEndDelay = 1f;     
    
    [Header("Input Settings")]
    [SerializeField] private KeyCode alternativeKey = KeyCode.Space; 
    
    private float pressStartTime;
    private float lastUnpressTime;
    
    private bool isPressing;
    
    private string currentMorseSequence = "";
    
    private float letterEndTimer = 0f;
    private float wordEndTimer = 0f;
    
    private enum PressState { None, Short, Long }
    private PressState lastPress = PressState.None;

    public event Action WrongSequenceEntered;
    public event Action RightLetterEntered;
    
    private Dictionary<string, char> morseCode = new Dictionary<string, char>()
    {
        {".-", 'A'}, {"-...", 'B'}, {"-.-.", 'C'}, {"-..", 'D'},
        {".", 'E'}, {"..-.", 'F'}, {"--.", 'G'}, {"....", 'H'},
        {"..", 'I'}, {".---", 'J'}, {"-.-", 'K'}, {".-..", 'L'},
        {"--", 'M'}, {"-.", 'N'}, {"---", 'O'}, {".--.", 'P'},
        {"--.-", 'Q'}, {".-.", 'R'}, {"...", 'S'}, {"-", 'T'},
        {"..-", 'U'}, {"...-", 'V'}, {".--", 'W'}, {"-..-", 'X'},
        {"-.--", 'Y'}, {"--..", 'Z'},
        {".----", '1'}, {"..---", '2'}, {"...--", '3'}, {"....-", '4'},
        {".....", '5'}, {"-....", '6'}, {"--...", '7'}, {"---..", '8'},
        {"----.", '9'}, {"-----", '0'},
        {".-.-.-", '.'}, {"--..--", ','}, {"..--..", '?'}, {".----.", '\''},
        {"-.-.--", '!'}, {"-..-.", '/'}, {"-.--.", '('}, {"-.--.-", ')'},
        {".-...", '&'}, {"---...", ':'}, {"-.-.-.", ';'}, {"-...-", '='},
        {".-.-.", '+'}, {"-....-", '-'}, {"..--.-", '_'}, {".-..-.", '"'},
        {"...-..-", '$'}, {".--.-.", '@'}
    };

    public List<char> Letters => morseCode.Values.ToList().GetRange(0, 26);
    
    void Update()
    {
        bool isPressed = Input.GetKey(alternativeKey) || Input.GetMouseButton(0);
        
        if (isPressed && !isPressing)
        {
            _morseSound.StartSound();
            
            pressStartTime = Time.time;
            isPressing = true;
            ResetTimers();
        }
        else if (!isPressed && isPressing)
        {
            _morseSound.StopSound();
            
            float pressDuration = Time.time - pressStartTime;
            isPressing = false;
            
            if (pressDuration < shortPressThreshold)
            {
                AddMorseSymbol(".");
                lastPress = PressState.Short;
                lastUnpressTime = Time.time;
            }
            else
            {
                AddMorseSymbol("-");
                lastPress = PressState.Long;
                lastUnpressTime = Time.time;
            }
        }

        if (!isPressing && lastUnpressTime + letterEndDelay < Time.time)
        {
            DecodeCurrentSequence();
        }
    }
    
    void AddMorseSymbol(string symbol)
    {
        currentMorseSequence += symbol;
        UpdateMorseDisplay();
    }
    
    void DecodeCurrentSequence()
    {
        if (!string.IsNullOrEmpty(currentMorseSequence))
        {
            if (morseCode.ContainsKey(currentMorseSequence))
            {
                char decodedChar = morseCode[currentMorseSequence];
                
                if (new string(decodedChar, 1)  == _letterToEnter.Value)
                    RightLetterEntered?.Invoke();
                
                AddDecodedChar(decodedChar);
            }
            else
            {
                WrongSequence();
            }
            
            currentMorseSequence = "";
            UpdateMorseDisplay();
        }
    }
    
    private void WrongSequence()
    {
        WrongSequenceEntered?.Invoke();
    }
    
    void AddDecodedChar(char c)
    {
        if (decodedText != null)
        {
            decodedText.text = "" + c;
        }
    }
    
    void ResetTimers()
    {
        letterEndTimer = 0f;
        wordEndTimer = 0f;
    }
    
    void UpdateMorseDisplay()
    {
        if (morseOutputText != null)
        {
            morseOutputText.text = currentMorseSequence;
        }
    }
}