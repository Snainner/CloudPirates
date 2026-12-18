using NaughtyAttributes;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Pool;

//https://docs.unity3d.com/2021.1/Documentation/ScriptReference/Pool.ObjectPool_1.html
public class ErrorSpawner : MonoBehaviour
{
    // Collection checks will throw errors if we try to release an item that is already in the pool.
    public bool PoolCollectionChecks = true;
    [SerializeField]
    RectTransform _canvasRect;
    RectTransform _otherCanvas;
    [SerializeField]
    GameObject _prefab;
    [SerializeField]
    float _interval = 0.2f;
    [SerializeField]
    float _duration = 2f;
    float _startTime;
    [SerializeField]
    int _maxWindows = 100;
    [SerializeField]
    float _screenMargin = 0.8f;

    public int Score;

    ObjectPool<ErrorWindowItem> _pool;
    //readonly Queue<GameObject> _active = new Queue<GameObject>();
    readonly LinkedList<ErrorWindowItem> _active = new LinkedList<ErrorWindowItem>(); //Linkedlist is used as it can store its own node for cheap search and it keeps the order of insertion
    private void OnEnable()
    {
        //EventManager.AddListener<ErrorWindowEvent>(OnErrorEvent);
    }
    private void Awake()
    {
        if( _pool == null )
            CreatePool();
    }
    public void SetSpawnRect( RectTransform canvasRect )
    {
        _otherCanvas = canvasRect;
    }
    void CreatePool()
    {
        _pool = new ObjectPool<ErrorWindowItem>(CreateWindow, OnGetWindow, OnReleaseWindow, OnDestroyWindow, PoolCollectionChecks,_maxWindows, _maxWindows);
    }
    ErrorWindowItem CreateWindow()
    {
        GameObject window = Instantiate(_prefab, _canvasRect);
        ErrorWindowItem item = window.GetComponent<ErrorWindowItem>();
        item.Init(this);
        return item;
    }

    void OnGetWindow(ErrorWindowItem window)
    {
        window.transform.SetAsLastSibling();
        window.gameObject.SetActive(true); 
    }

    void OnReleaseWindow(ErrorWindowItem window)
    {
        window.gameObject.SetActive(false);
    }

    void OnDestroyWindow(ErrorWindowItem window)
    {
        Destroy(window.gameObject);
        Destroy(window);
    }

    //void OnErrorEvent(ErrorWindowEvent e)
    //{
    //    //ChangeCursorState(true);
    //    StartSpawningDebug();
    //}
    [Button]
    public async void StartSpawningDebug()
    {
        Score = 0;
        //StartCoroutine(SpawnWindows());
        await SpawnWindowsAsync(_interval, _duration, _canvasRect);
        //Send score to ui and to reward factory for better item 
        CloseRemaining();
        //ChangeCursorState(false);
    }
    
    public async Task SpawnEvent()
    {
        await SpawnWindowsAsync(_interval, _duration, _canvasRect);
        CloseRemaining() ;
    }
    public async Awaitable SpawnWindowsAsync(float interval,float duration, RectTransform canvas, bool decreaseInterval = false)
    {
        Vector2 half = canvas.rect.size / 2;
        _startTime = Time.time + duration;

        if (decreaseInterval)
            interval += 0.5f;

        while (Time.time < _startTime)
        {
            if (_active.Count >= _maxWindows)
                Close(_active.First.Value); //recycle oldest

            var window = _pool.Get();
            ((RectTransform)window.transform).anchoredPosition = new Vector2
                (Random.Range(-half.x * _screenMargin, half.x * _screenMargin),
                Random.Range(-half.y * _screenMargin, half.y * _screenMargin));

            window.node = _active.AddLast(window);

            if(interval > .1f)
            {
                interval -= .1f;
                interval = Mathf.Clamp(interval, 0.1f, 1.2f);
            }

            await Awaitable.WaitForSecondsAsync(interval);
        }
    }

    void CloseRemaining()
    {
        foreach (var window in _active)
        {
            OnReleaseWindow(window);
        }
    }
    public void Close(ErrorWindowItem window)
    {
        //Score++;
        Debug.Log(Score);
        if (window == null)
            return;
        _active.Remove(window);
        window.node = null;
        _pool.Release(window);
    }

    void ChangeCursorState(bool enable)
    {
        if(enable)
        {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
            return;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }
}

#region Depreciated
//IEnumerator SpawnWindows()
//{
//    Vector2 half = _canvasRect.rect.size / 2;
//    _startTime = Time.time + _duration;
//    while (Time.time < _startTime)
//    {
//        if (_active.Count >= _maxWindows)
//            Close(_active.First.Value); //recycle oldest

//        var window = _pool.Get();
//        ((RectTransform)window.transform).anchoredPosition = new Vector2
//            (Random.Range(-half.x * _screenMargin, half.x * _screenMargin),
//            Random.Range(-half.y * _screenMargin, half.y * _screenMargin));

//        window.node = _active.AddLast(window);
//        yield return new WaitForSeconds(_interval);

//    }

//    yield return new WaitForSeconds(_interval);
//    CloseRemaining();
//}
#endregion