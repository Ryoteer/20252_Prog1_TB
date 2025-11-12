using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeEnemyHit : MonoBehaviour
{
    private MeleeEnemyBehaviour _parent;

    private void Start()
    {
        _parent = GetComponentInParent<MeleeEnemyBehaviour>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent(out PlayerBehaviour player))
        {
            player.TakeDamage(_parent.Dmg);
        }
    }
}
