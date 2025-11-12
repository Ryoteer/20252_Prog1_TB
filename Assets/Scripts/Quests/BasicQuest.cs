using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BasicQuest : MonoBehaviour
{
    [Header("<color=orange>Quest</color>")]
    [SerializeField] private int _orcsToKill = 5;
    [SerializeField] private EnemySpawner[] _spawners;

    [Header("<color=orange>Renderers</color>")]
    [SerializeField] private SpriteRenderer _completeQuestSprite;
    [SerializeField] private ParticleSystem[] _questParticleSystems;

    [Header("<color=orange>UI</color>")]
    [SerializeField] private Canvas _questCanvas;
    [SerializeField] private TextMeshProUGUI _questText;

    private void Start()
    {
        _completeQuestSprite.enabled = false;
        _questCanvas.enabled = false;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent(out PlayerBehaviour player))
        {
            _questCanvas.enabled = true;

            if(player.ActualKills >= _orcsToKill)
            {
                foreach(EnemySpawner spawner in _spawners)
                {
                    spawner.IsActive = false;
                }
                foreach(ParticleSystem particleSystem in _questParticleSystems)
                {
                    ParticleSystem.MainModule module = particleSystem.main;
                    module.startColor = Color.green;
                    particleSystem.Play();
                }
                _questText.color = Color.green;
                _questText.text = $"Quest\n complete!";
                _completeQuestSprite.enabled = true;
                player.OnVictory();
            }
            else
            {
                foreach (ParticleSystem particleSystem in _questParticleSystems)
                {
                    ParticleSystem.MainModule module = particleSystem.main;
                    module.startColor = Color.red;
                    particleSystem.Play();
                }
                _questText.color = Color.red;
                _questText.text = $"There's still\n {_orcsToKill - player.ActualKills} orcs\n to defeat!";
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<PlayerBehaviour>())
        {
            _questText.color = Color.white;
            _questText.text = string.Empty;
            _questCanvas.enabled = false;
        }
    }
}
