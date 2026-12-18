using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ErrorWindowItem : MonoBehaviour
{
    [SerializeField]
    Button _closeButton;

    public LinkedListNode<ErrorWindowItem> node;
    ErrorSpawner _parent;
    public void Init(ErrorSpawner parent)
    {
        _parent = parent;
    }
    private void OnEnable()
    {
        _closeButton.onClick.AddListener(CloseWindow);
    }

    private void OnDisable()
    {
        _closeButton.onClick.RemoveListener(CloseWindow);
    }

    void CloseWindow()
    {
        //gameObject.SetActive(false);
        _parent.Score++;
        _parent.Close(this);
    }
}
