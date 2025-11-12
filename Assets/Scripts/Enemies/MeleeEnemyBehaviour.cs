using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class MeleeEnemyBehaviour : MonoBehaviour
{
    [Header("<color=red>Animation</color>")]
    [SerializeField] private string _moveBoolName = "isMoving";
    [SerializeField] private string _attackTriggerName = "onAttack";
    [SerializeField] private string _damageTriggerName = "onDamage";
    [SerializeField] private string _deathTriggerName = "onDeath";

    [Header("<color=red>Audio</color>")]
    [SerializeField] private AudioClip _damageClip;
    [SerializeField] private AudioClip[] _attackClips;
    [SerializeField] private AudioClip _walkClip;

    [Header("<color=red>Behaviour</color>")]
    [SerializeField] private float _attackDistance = 1.5f;
    [SerializeField] private float _attackInterval = 0.5f;
    [SerializeField] private float _chaseDistance = 7.5f;
    [SerializeField] private Collider2D _hitCollider;
    [SerializeField] private int _dmg = 2;
    public int Dmg { get { return _dmg; } }
    [SerializeField] private int _maxHP = 20;

    [Header("<color=red>Physics</color>")]
    [SerializeField] private float _moveSpeed = 3.0f;

    private bool _isAlive = true, _isAttacking = false, _isChasing = false, _isOnContact = false;
    private int _actualHP = 0;
    private float _actualInterval = 0.0f;

    private Animator _animator;
    private AudioSource _source;
    private Collider2D _collider;
    private PlayerBehaviour _player;
    public PlayerBehaviour Player { get { return _player; } set { _player = value; } }
    private Rigidbody2D _rb2D;
    private SpriteRenderer _renderer;
    private Transform _target;
    public Transform Target { get { return _target; } set { _target = value; } }

    private Vector3 _moveDir = new();

    private void Awake()
    {
        _source = GetComponent<AudioSource>();

        _collider = GetComponent<Collider2D>();
        
        _rb2D = GetComponent<Rigidbody2D>();
        _rb2D.constraints = RigidbodyConstraints2D.FreezeRotation;

        _hitCollider.enabled = false;

        _actualHP = _maxHP;
    }

    private void Start()
    {
        _animator = GetComponentInChildren<Animator>();
        _renderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        if (!_isAlive || !_player.IsAlive || _player.HasWon) return;

        if (_isOnContact)
        {
            if(_actualInterval <= 0.0f)
            {
                Attack();

                _actualInterval = _attackInterval;
            }
            else
            {
                _actualInterval -= Time.deltaTime;
            }
        }

        if ((_player.transform.position - transform.position).sqrMagnitude < (_attackDistance * _attackDistance))
        {
            _animator.SetBool(_moveBoolName, false);
            _animator.SetTrigger(_attackTriggerName);
        }
        else if ((_player.transform.position - transform.position).sqrMagnitude < (_chaseDistance * _chaseDistance))
        {
            _animator.SetBool(_moveBoolName, true);
        }
        else
        {
            _animator.SetBool(_moveBoolName, false);
        }

        _moveDir = (_target.position - transform.position).normalized;
    }

    private void FixedUpdate()
    {
        if (!_isAlive || !_player.IsAlive || _player.HasWon) return;

        if (_animator.GetBool(_moveBoolName))
        {
            _renderer.flipX = _player.transform.position.x < transform.position.x;

            Movement(_moveDir);
        }
    }

    private void Attack()
    {
        _player.TakeDamage(_dmg);
    }

    public void HitState(int state)
    {
        switch (state)
        {
            case 0:
                _hitCollider.enabled = false;
                break;
            case 1:
                _hitCollider.enabled = true;
                break;
        }
    }

    private void Movement(Vector3 dir)
    {
        _rb2D.MovePosition(transform.position + _moveDir * _moveSpeed * Time.fixedDeltaTime);
    }

    public void PlayAttackAudioClip()
    {
        if (_source.isPlaying) _source.Stop();

        _source.clip = _attackClips[Random.Range(0, _attackClips.Length)];

        _source.Play();
    }

    public void PlayDamageAudioClip()
    {
        if (_source.isPlaying) _source.Stop();

        _source.clip = _damageClip;

        _source.Play();
    }

    public void PlayWalkAudioClip()
    {
        if (_source.isPlaying) _source.Stop();

        _source.clip = _walkClip;

        _source.Play();
    }

    public void TakeDamage(int dmg)
    {
        _actualHP -= dmg;

        if(_actualHP <= 0)
        {
            _isAlive = false;
            _collider.enabled = false;
            _player.ActualKills++;
            _animator.SetTrigger(_deathTriggerName);
            Destroy(gameObject, 1.5f);
        }
        else
        {
            _animator.SetTrigger(_damageTriggerName);
        }
    }
}
