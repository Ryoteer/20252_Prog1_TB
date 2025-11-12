using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("<color=red>Behaviour</color>")]
    [SerializeField] private int _totalInstances = 5;
    [SerializeField] private float _spawnInterval = 5.0f;

    [Header("<color=red>Objects</color>")]
    [SerializeField] private PlayerBehaviour _player;
    [SerializeField] private GameObject _meleeEnemy;
    [SerializeField] private Transform[] _spawnPoints;

    private bool _isActive = true;
    public bool IsActive { get { return _isActive; } set { _isActive = value; } }
    private int _actualInstance = 0;
    private float _actualInterval = 0.0f;

    private Transform _selectedPoint;

    private void Update()
    {
        if (!_isActive) return;

        if(_actualInterval <= 0.0f && _actualInstance < _totalInstances)
        {
            _selectedPoint = _spawnPoints[Random.Range(0, _spawnPoints.Length)];

            MeleeEnemyBehaviour mE = Instantiate(_meleeEnemy, _selectedPoint.position, Quaternion.identity).GetComponent<MeleeEnemyBehaviour>();

            mE.Player = _player;

            mE.Target = _player.transform;

            _actualInstance++;

            _actualInterval = _spawnInterval;
        }
        else
        {
            _actualInterval -= Time.deltaTime;
        }
    }
}
