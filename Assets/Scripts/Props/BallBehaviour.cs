using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallBehaviour : MonoBehaviour
{
    [Header("Debugger")]
    [SerializeField] private int _scoreCount = 0;

    private Rigidbody2D _rb2D;

    private Vector3 _spawnPosition;

    private void Start()
    {
        _rb2D = GetComponent<Rigidbody2D>();

        _spawnPosition = transform.position;
    }

    public void AddScore()
    {
        _scoreCount++;

        Debug.Log($"GOL! Vas metiendo {_scoreCount} gol(es).");
    }

    public void ResetPosition()
    {
        transform.position = _spawnPosition;

        _rb2D.velocity = Vector2.zero;
    }
}
