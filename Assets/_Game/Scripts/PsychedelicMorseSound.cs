using UnityEngine;

public class PsychedelicMorseSound : MonoBehaviour
{
    private AudioSource audioSource;
    
    [Header("Core Settings")]
    [SerializeField] private float baseFrequency = 800f;
    [SerializeField] private float sampleRate = 44100f;
    [SerializeField] private float baseVolume = 0.5f;
    
    [Header("Horror Effects")]
    [SerializeField] private bool useRandomWalkFrequency = true;  // Случайное блуждание частоты
    [SerializeField] private float frequencyWalkSpeed = 2f;       // Скорость блуждания
    [SerializeField] private float frequencyWalkRange = 150f;     // Диапазон блуждания (Hz)
    [SerializeField] private bool addRingModulation = true;       // Кольцевая модуляция
    [SerializeField] private float ringModFreq = 3f;              // Частота кольцевой модуляции
    [SerializeField] private float ringModDepth = 0.4f;           // Глубина кольцевой модуляции
    [SerializeField] private bool addNoiseFloor = true;           // Фоновый шум
    [SerializeField] private float noiseLevel = 0.05f;            // Уровень шума
    
    private float phase = 0f;
    private float currentFrequency;
    private float frequencyWalkPhase = 0f;
    private System.Random random = new System.Random();
    
    void Start()
    {
        audioSource = gameObject.AddComponent<AudioSource>();
        audioSource.loop = true;
        audioSource.playOnAwake = false;
        
        currentFrequency = baseFrequency;
        
        int duration = 30;
        AudioClip clip = AudioClip.Create("MorseBeep", (int)(sampleRate * duration), 1, (int)sampleRate, true, OnAudioRead);
        audioSource.clip = clip;
    }
    
    void OnAudioRead(float[] data)
    {
        for (int i = 0; i < data.Length; i++)
        {
            float deltaTime = 1f / sampleRate;
            
            // Случайное блуждание частоты (эффект "сумасшествия")
            if (useRandomWalkFrequency)
            {
                frequencyWalkPhase += deltaTime * frequencyWalkSpeed;
                float walkValue = Mathf.Sin(frequencyWalkPhase) + 
                                 Mathf.Sin(frequencyWalkPhase * 2.3f) * 0.5f +
                                 Mathf.Sin(frequencyWalkPhase * 5.7f) * 0.3f;
                currentFrequency = baseFrequency + walkValue * frequencyWalkRange;
            }
            
            // Основной сигнал
            float sample = Mathf.Sin(2 * Mathf.PI * currentFrequency * phase / sampleRate);
            
            // Кольцевая модуляция (эффект "роботизации" и страха)
            if (addRingModulation)
            {
                float modulator = Mathf.Sin(2 * Mathf.PI * ringModFreq * Time.time);
                sample = sample * (1f - ringModDepth) + 
                        (sample * modulator) * ringModDepth;
            }
            
            // Добавляем шум для атмосферы
            if (addNoiseFloor)
            {
                float noise = (float)(random.NextDouble() * 2f - 1f) * noiseLevel;
                sample += noise;
            }
            
            // Применяем громкость с легкой пульсацией
            float pulse = 0.8f + Mathf.Sin(Time.time * 4f) * 0.2f;
            sample *= baseVolume * pulse;
            
            sample = Mathf.Clamp(sample, -1f, 1f);
            data[i] = sample;
            phase++;
            
            if (phase >= sampleRate)
                phase -= sampleRate;
        }
    }
    
    public void StartSound()
    {
        if (!audioSource.isPlaying)
        {
            phase = 0;
            frequencyWalkPhase = (float)random.NextDouble() * Mathf.PI * 2f;
            audioSource.Play();
        }
    }
    
    public void StopSound()
    {
        if (audioSource.isPlaying)
            audioSource.Stop();
    }
}