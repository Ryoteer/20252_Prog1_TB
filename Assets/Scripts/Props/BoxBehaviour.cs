using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class BoxBehaviour : MonoBehaviour
{
    private Color _debugTextColor = Color.white;

    private void Start()
    {
        _debugTextColor = GetComponent<SpriteRenderer>().color;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerBehaviour>())
        {
            Debug.Log($"<color=#{_debugTextColor.ToHexString()}>{name}</color>: el jugador empieza a colisionar.");
        }
        else
        {
            Debug.Log($"<color=#{_debugTextColor.ToHexString()}>{name}</color>: empieza a colisionar.");
        }
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerBehaviour>())
        {
            Debug.Log($"<color=#{_debugTextColor.ToHexString()}>{name}</color>: el jugador mantiene la colisión.");
        }
        else
        {
            Debug.Log($"<color=#{_debugTextColor.ToHexString()}>{name}</color>: mantiene la colisión.");
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.GetComponent<PlayerBehaviour>())
        {
            Debug.Log($"<color=#{_debugTextColor.ToHexString()}>{name}</color>: el jugador deja de colisionar.");
        }
        else
        {
            Debug.Log($"<color=#{_debugTextColor.ToHexString()}>{name}</color>: dejad de colisionar.");
        }
    }
}
