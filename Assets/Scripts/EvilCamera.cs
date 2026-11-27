using System;
using System.Collections;
using UnityEngine;

public class EvilCamera : MonoBehaviour
{
    [SerializeField] private Transform _waypoint1;
    [SerializeField] private Transform _waypoint2;
    [SerializeField] private Transform _waypoint3;
    [SerializeField] private float _waitTime = 1f;
    [SerializeField] private float _rotationSpeed = 45f;

    public event Action PlayerDetected;
    public event Action PlayerLost;

    private Coroutine _loopRoutine;
    private Coroutine _lookAtPlayerRoutine;
    private bool _isPlayerInZone;

    private void Start()
    {
        _loopRoutine = StartCoroutine(LoopLookAt());
    }

    private IEnumerator LoopLookAt()
    {
        while (true)
        {
            yield return StartCoroutine(LookAtPoint(_waypoint1));
            yield return StartCoroutine(LookAtPoint(_waypoint2));
            yield return StartCoroutine(LookAtPoint(_waypoint3));
        }
    }

    private IEnumerator LookAtPoint(Transform point)
    {
        Vector3 direction = point.position - transform.position;
        Quaternion targetRotation = Quaternion.LookRotation(direction);

        while (Quaternion.Angle(transform.rotation, targetRotation) > 0.1f)
        {
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                _rotationSpeed * Time.deltaTime
            );

            yield return null;
        }

        transform.rotation = targetRotation;
        yield return new WaitForSeconds(_waitTime);
    }

    private IEnumerator LookAtPlayer(Transform targetPlayer)
    {
        while (true)
        {
            Vector3 direction = targetPlayer.position - transform.position;
            Quaternion targetRotation = Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                targetRotation,
                _rotationSpeed * Time.deltaTime
            );

            yield return null;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent(out Mover player))
        {
            if (_isPlayerInZone)
                return;

            _isPlayerInZone = true;
            StopCoroutine(_loopRoutine);
            _lookAtPlayerRoutine = StartCoroutine(LookAtPlayer(player.transform));
            PlayerDetected?.Invoke();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Mover player))
        {
            if (!_isPlayerInZone)
                return;

            _isPlayerInZone = false;
            StopCoroutine(_lookAtPlayerRoutine);
            _loopRoutine = StartCoroutine(LoopLookAt());
            PlayerLost?.Invoke();
        }
    }
}


