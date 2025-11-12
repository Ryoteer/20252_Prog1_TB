using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CursorBehaviour : MonoBehaviour
{
    [Header("<color=orange>Cursor</color>")]
    [SerializeField] private bool _isCursorVisible = true;
    [SerializeField] private CursorLockMode _lockMode = CursorLockMode.None;

    [Header("<color=orange>UI</color>")]
    [SerializeField] private bool _usesCustomCursor = false;
    [SerializeField] private Canvas _customCursor;

    private Camera _camera;

    private void Start()
    {
        Cursor.visible = _isCursorVisible;
        if (_usesCustomCursor)
        {
            _camera = Camera.main;

            Cursor.visible = false;
            _customCursor.enabled = true;
        }
        else if (_customCursor)
        {
            _customCursor.enabled = false;
        }
        Cursor.lockState = _lockMode;
    }

    private void Update()
    {
        if (_usesCustomCursor)
        {
            _customCursor.transform.position = _camera.ScreenToWorldPoint(Input.mousePosition);
        }
    }
}
