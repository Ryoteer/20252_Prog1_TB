using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ArrowBehaviour : MonoBehaviour
{
    [Header("Behaviours")]
    [SerializeField] private int _dmg = 5;
    [SerializeField] private float _lifetime = 5.0f;

    [Header("Physics")]
    [SerializeField] private float _moveSpeed = 5.0f;

    private float _actualLifetime = 0.0f;

    private SpriteRenderer _renderer;

    private void Start()
    {
        _renderer = GetComponent<SpriteRenderer>();

        Destroy(gameObject, _lifetime);
    }

    public void SetDirection(Vector2 fireInput)
    {
        if(fireInput.x < 0.0f)
        {
            transform.Rotate(0.0f, 0.0f, 180.0f);
        }
        else if(fireInput.y != 0.0f)
        {
            transform.Rotate(0.0f, 0.0f, 90.0f * Mathf.Sign(fireInput.y));
        }
    }

    private void Update()
    {
        transform.position += transform.right * _moveSpeed * Time.deltaTime;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent(out MeleeEnemyBehaviour meleeEnemy))
        {
            meleeEnemy.TakeDamage(_dmg);

            Destroy(gameObject);
        }
        else if(collision.gameObject.layer == 29 || collision.gameObject.layer == 31)
        {
            Destroy(gameObject);
        }
    }
}
