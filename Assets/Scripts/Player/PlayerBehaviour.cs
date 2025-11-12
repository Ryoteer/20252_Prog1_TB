using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerBehaviour : MonoBehaviour
{
    [Header("<color=blue>Animation</color>")]
    [SerializeField] private string _inputFloatName = "inputMagnitude";
    [SerializeField] private string _bowTriggerName = "onBowAttack";
    [SerializeField] private string _damageTriggerName = "onDamage";
    [SerializeField] private string _deathTriggerName = "onDeath";
    [SerializeField] private string _victoryTriggerName = "onVictory";

    [Header("<color=blue>Audio</color>")]
    [SerializeField] private AudioClip _damageClip;
    [SerializeField] private AudioClip[] _fireClips;
    [SerializeField] private AudioClip _walkClip;

    [Header("<color=blue>Behaviour</color>")]
    [SerializeField] private float _maxHP = 50.0f;
    [SerializeField] private float _maxStamina = 100.0f;
    [SerializeField] private float _sprintMult = 2.5f;
    [SerializeField] private float _sprintStaminaDrain = 12.5f;
    [SerializeField] private float _staminaRegen = 10.0f;

    [Header("<color=blue>Inputs</color>")]
    [SerializeField] private KeyCode _fireKey = KeyCode.Mouse0;
    [SerializeField] private KeyCode _sprintKey = KeyCode.LeftShift;

    [Header("<color=blue>Objects</color>")]
    [SerializeField] private GameObject _arrowPreFab;
    [SerializeField] private float _fireInterval = 0.25f;

    [Header("<color=blue>Physics</color>")]
    [SerializeField] private float _moveSpeed = 3.5f;
    [SerializeField] private float _rotSpeed = 75.0f;

    [Header("<color=blue>Renderer</color>")]
    [SerializeField] private TrailRenderer _trail;

    [Header("<color=blue>UI</color>")]
    [SerializeField] private Image _lifeBarImage;
    [SerializeField] private float _lifeBarSpeed = 0.25f;
    [SerializeField] private Image _staminaBarImage;

    private bool _hasWon = false, _isAlive = true, _isDamaged = false, _isFiring = false;
    public bool IsAlive { get { return _isAlive; } }
    public bool HasWon { get { return _hasWon; } }
    private float _actualFireInterval = 0.0f, _actualHP = 0.0f, _actualKills = 0.0f, _actualSpeed = 0.0f, _actualStamina = 0.0f, _targetHP = 0.0f;
    public float ActualKills { get { return _actualKills; } set { _actualKills = value; } }

    private Animator _animator;
    private AudioSource _source;
    private Rigidbody2D _rb2D;
    private SpriteRenderer _renderer;

    private Vector2 _fireInputs = new(), _moveInputs = new(), _storedFireInput = new();
    private Vector3 _moveDir = new(), _fireDir = new();
    public Vector3 MoveDir { get { return _moveDir; } }

    private void Awake()
    {
        _rb2D = GetComponent<Rigidbody2D>();
        _rb2D.constraints = RigidbodyConstraints2D.FreezeRotation;

        _source = GetComponent<AudioSource>();

        _actualHP = _maxHP;
        _targetHP = _actualHP;
        _actualSpeed = _moveSpeed;
        _actualStamina = _maxStamina;

        _trail.emitting = false;

        _lifeBarImage.fillAmount = _actualHP / _maxHP;
    }

    private void Start()
    {
        _animator = GetComponentInChildren<Animator>();
        _renderer = GetComponentInChildren<SpriteRenderer>();
    }

    private void Update()
    {
        HealthBar();

        if (!_isAlive || _hasWon) return;

        #region Inputs en Unity
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    Debug.Log($"<color=green>Apretaste</color> la barra espaciadora.");
        //}
        //else if (Input.GetKey(KeyCode.Space))
        //{
        //    Debug.Log($"<color=yellow>Se est� apretando</color> la barra espaciadora.");
        //}
        //else if (Input.GetKeyUp(KeyCode.Space))
        //{
        //    Debug.Log($"<color=red>Soltaste</color> la barra espaciadora.");
        //}

        //if(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        //{
        //    _playerDir.y = 1.0f;
        //}
        //else if(Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        //{
        //    _playerDir.y = -1.0f;
        //}
        //else
        //{
        //    _playerDir.y = 0.0f;
        //}

        //if (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        //{
        //    _playerDir.x = 1.0f;
        //}
        //else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        //{
        //    _playerDir.x = -1.0f;
        //}
        //else
        //{
        //    _playerDir.x = 0.0f;
        //}

        //_playerDir.x = Input.GetAxis("Horizontal");
        //_playerDir.y = Input.GetAxis("Vertical");

        //_playerDir.x = Input.GetAxisRaw("Horizontal");
        //_playerDir.y = Input.GetAxisRaw("Vertical");

        //Debug.Log($"Player Dir Vector: X : {_playerDir.x}; Y : {_playerDir.y}.");
        #endregion

        //Time.deltaTime = Tiempo que paso entre el ultimo frame y el actual.

        _moveInputs.x = Input.GetAxis("Horizontal");
        _moveInputs.y = Input.GetAxis("Vertical");
        _animator.SetFloat(_inputFloatName, _moveInputs.magnitude);

        _fireInputs.x = Input.GetAxisRaw("FireHorizontal");
        _fireInputs.y = Input.GetAxisRaw("FireVertical");

        _moveDir = (transform.right * _moveInputs.x + transform.up * _moveInputs.y).normalized;        

        if ((_fireInputs.x != 0.0f || _fireInputs.y != 0.0f) && !_isFiring)
        {
            _storedFireInput = _fireInputs;

            _renderer.flipX = _storedFireInput.x < 0.0f;

            _animator.SetTrigger(_bowTriggerName);
        }
        else
        {
            _actualFireInterval -= Time.deltaTime;
        }

        if (_moveInputs.sqrMagnitude != 0.0f && Input.GetKey(_sprintKey) && _actualStamina > 0.0f)
        {
            _actualSpeed = _moveSpeed * _sprintMult;

            if (!_trail.emitting)
            {
                _trail.emitting = true;
            }

            _actualStamina -= Time.deltaTime * _sprintStaminaDrain;

            _staminaBarImage.fillAmount = _actualStamina / _maxStamina;
        }
        else if (_actualStamina < _maxStamina)
        {
            _actualSpeed = _moveSpeed;

            if (_trail.emitting)
            {
                _trail.emitting = false;
            }

            _actualStamina += Time.deltaTime * _staminaRegen;

            _staminaBarImage.fillAmount = _actualStamina / _maxStamina;
        }        

        #region Llamados de ejemplo
        //if (_moveInputs.sqrMagnitude != 0.0f)
        //{
        //    StrafeMovement(_moveInputs);
        //}

        //if (_moveInputs.sqrMagnitude != 0.0f)
        //{
        //    RotateMovement(_moveInputs);
        //}
        #endregion
    }

    private void FixedUpdate()
    {
        if (!_isAlive || _hasWon) return;

        if (_moveDir.sqrMagnitude != 0.0f)
        {
            _renderer.flipX = _moveInputs.x < 0.0f;

            PhysicsMovement(_moveInputs);
        }
    }

    public void Fire()
    {
        ArrowBehaviour arrow = Instantiate(_arrowPreFab, transform.position, Quaternion.identity).GetComponent<ArrowBehaviour>();
        arrow.SetDirection(_storedFireInput);
    }

    public void LoadScene(string sceneName)
    {
        SceneManager.LoadScene(sceneName);
    }

    private void PhysicsMovement(Vector3 dir)
    {
        //_rb2D.velocity += dir * _moveSpeed * Time.deltaTime;

        //_rb2D.AddForce(transform.position + _moveDir * _moveSpeed * Time.deltaTime, ForceMode2D.Force);

        _rb2D.MovePosition(transform.position + dir * _actualSpeed * Time.fixedDeltaTime);
    }

    public void OnVictory()
    {
        _hasWon = true;
        _animator.SetTrigger(_victoryTriggerName);
    }

    public void PlayDamageAudioClip()
    {
        if (_source.isPlaying) _source.Stop();

        _source.clip = _damageClip;

        _source.Play();
    }

    public void PlayFireAudioClip()
    {
        if (_source.isPlaying) _source.Stop();

        _source.clip = _fireClips[Random.Range(0, _fireClips.Length)];

        _source.Play();
    }

    public void PlayWalkAudioClip()
    {
        if (_source.isPlaying) _source.Stop();

        _source.clip = _walkClip;

        _source.Play();
    }

    public void PrintConsoleMessage(string message)
    {
        Debug.Log($"<color=blue>{name}</color>: {message}");
    }

    public void SetDamageState(int state)
    {
        switch (state)
        {
            case 0:
                _isDamaged = false;
                break;
            case 1:
                _isDamaged = true;
                break;
        }
    }

    public void SetFireState(int state)
    {
        switch (state)
        {
            case 0:
                _isFiring = false;
                break;
            case 1:
                _isFiring = true;
                break;
        }
    }

    public void TakeDamage(int dmg)
    {
        if (_isDamaged) return;

        _actualHP -= dmg;

        _targetHP = _actualHP / _maxHP;

        if (_actualHP <= 0)
        {
            _isAlive = false;
            _animator.SetTrigger(_deathTriggerName);
        }
        else
        {
            _animator.SetTrigger(_damageTriggerName);
        }
    }

    private void HealthBar()
    {
        _lifeBarImage.fillAmount = Mathf.MoveTowards(_lifeBarImage.fillAmount, _targetHP, _lifeBarSpeed * Time.deltaTime);
    }

    #region Metodos de ejemplo
    //private void StrafeMovement(Vector2 dir)
    //{
    //    _moveDir = (transform.right * dir.x + transform.up * dir.y);

    //    transform.position += _moveDir * _moveSpeed * Time.deltaTime;
    //}

    //private void RotateMovement(Vector2 dir)
    //{
    //    _moveDir = transform.up * dir.y;

    //    transform.position += _moveDir * _moveSpeed * Time.deltaTime;

    //    transform.Rotate(transform.forward * -dir.x * _rotSpeed * Time.deltaTime);
    //}
    #endregion
}
