using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurretBehaviour : MonoBehaviour
{
    [Header("<color=red>Behaviours</color>")]
    [SerializeField] private Transform _barrel;
    [SerializeField] private float _activationRadius = 7.5f;
    [SerializeField] private Transform _target;

    [Header("<color=red>Renderer</color>")]
    [SerializeField] private SpriteRenderer _barrelRenderer;

    private float _distance = 0.0f;

    private void Update()
    {
        _distance = Vector3.Distance(_target.position, transform.position);

        _barrelRenderer.enabled = _distance <= _activationRadius;

        if (_distance < _activationRadius)
        {
            _barrel.rotation = Quaternion.LookRotation(transform.forward, (_target.position - _barrel.position).normalized);
        }
    }
}
