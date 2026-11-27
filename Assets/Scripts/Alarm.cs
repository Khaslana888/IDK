using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class AlarmBlink : MonoBehaviour
{
    [SerializeField] private EvilCamera _camera;
    [SerializeField] private float _blinkInterval = 0.3f;

    private Renderer _renderer;
    private Color _defaultColor;
    private Coroutine _blinkRoutine;
    private WaitForSeconds _wait;
    private bool _isBlinking;

    private void Awake()
    {
        _renderer = GetComponent<Renderer>();
        _defaultColor = _renderer.material.color;
        _wait = new WaitForSeconds(_blinkInterval);
    }

    private void OnEnable()
    {
        _camera.PlayerDetected += OnPlayerDetected;
        _camera.PlayerLost += OnPlayerLost;
    }

    private void OnDisable()
    {
        _camera.PlayerDetected -= OnPlayerDetected;
        _camera.PlayerLost -= OnPlayerLost;
        StopBlinking();
    }

    private void OnPlayerDetected()
    {
        if (_isBlinking)
            return;

        _isBlinking = true;
        _blinkRoutine = StartCoroutine(Blink());
    }

    private void OnPlayerLost()
    {
        StopBlinking();
    }

    private void StopBlinking()
    {
        if (!_isBlinking)
            return;

        _isBlinking = false;
        StopCoroutine(_blinkRoutine);
        _renderer.material.color = _defaultColor;
    }

    private IEnumerator Blink()
    {
        while (true)
        {
            _renderer.material.color = Color.red;
            yield return _wait;
            _renderer.material.color = _defaultColor;
            yield return _wait;
        }
    }
}