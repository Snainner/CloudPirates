using UnityEngine;

public class Billboard : MonoBehaviour
{
    
    Transform _cam;
    SpriteRenderer _renderer;

    private void Start()
    {
        _cam = Camera.main.transform;
        _renderer = GetComponent<SpriteRenderer>();
    }

    private void LateUpdate()
    {
        if(_renderer.isVisible)
            transform.rotation = _cam.rotation;
    }
}
