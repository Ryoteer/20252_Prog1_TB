using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeleeEnemyAvatar : MonoBehaviour
{
    private MeleeEnemyBehaviour _parent;

    private void Start()
    {
        _parent = GetComponentInParent<MeleeEnemyBehaviour>();
    }

    public void HitState(int state)
    {
        _parent.HitState(state);
    }

    public void PlayAttackAudioClip()
    {
        _parent.PlayAttackAudioClip();
    }

    public void PlayDamageAudioClip()
    {
        _parent.PlayDamageAudioClip();
    }    

    public void PlayWalkAudioClip()
    {
        _parent.PlayWalkAudioClip();
    }
}
