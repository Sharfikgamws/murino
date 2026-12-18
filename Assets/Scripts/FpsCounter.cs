using UnityEngine;
using TMPro;

public class FpsCounter : MonoBehaviour 
{
    [SerializeField] private TextMeshProUGUI _fpsText;
    [SerializeField] private int _frameRange = 60;
    [SerializeField] private float _updateInterval = 0.2f; 

    private int[] _fpsBuffer;
    private int _fpsBufferIndex;
    private float _nextUpdateTimeout;

    public int AverageFPS { get; private set; }

    private void Update() 
    {
        if (_fpsBuffer == null || _fpsBuffer.Length != _frameRange) InitializeBuffer();

        UpdateBuffer();
        CalculateFps();

        if (Time.unscaledTime >= _nextUpdateTimeout)
        {
            if (_fpsText != null)
            {
                _fpsText.text = string.Format("{0} FPS", AverageFPS);
            }
            _nextUpdateTimeout = Time.unscaledTime + _updateInterval;
        }
    }

    private void InitializeBuffer() 
    {
        if (_frameRange <= 0) _frameRange = 1;
        _fpsBuffer = new int[_frameRange];
        _fpsBufferIndex = 0;
    }

    private void UpdateBuffer() 
    {
        _fpsBuffer[_fpsBufferIndex++] = (int)(1f / Time.unscaledDeltaTime);
        if (_fpsBufferIndex >= _frameRange) _fpsBufferIndex = 0;
    }

    private void CalculateFps() 
    {
        int sum = 0;
        for (int i = 0; i < _frameRange; i++)
        {
            sum += _fpsBuffer[i];
        }
        AverageFPS = sum / _frameRange;
    }
}

