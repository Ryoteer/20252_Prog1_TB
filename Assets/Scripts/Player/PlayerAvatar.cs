using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAvatar : MonoBehaviour
{
    private PlayerBehaviour _parent;

    private void Start()
    {
        _parent = GetComponentInParent<PlayerBehaviour>();
    }

    public void Fire()
    {
        _parent.Fire();
    }

    public void LoadScene(string sceneName)
    {
        _parent.LoadScene(sceneName);
    }

    public void PlayDamageAudioClip()
    {
        _parent.PlayDamageAudioClip();
    }

    public void PlayFireAudioClip()
    {
        _parent.PlayFireAudioClip();
    }

    public void PlayWalkAudioClip()
    {
        _parent.PlayWalkAudioClip();
    }

    public void SetDamageState(int state)
    {
        _parent.SetDamageState(state);
    }

    public void SetFireState(int state)
    {
        _parent.SetFireState(state);
    }
}
