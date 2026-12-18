using UnityEngine;

public class PlayerManager : MonoBehaviour
{
    [SerializeField]
    PlayerSettings _settings;
    public PlayerSettings Settings { get { return _settings; }}

    Camera _mainCam;
    GameObject _planeGo;
    GameObject _gunGo;
    GameObject _camGo;
    GameObject _playerCompGo; //General player specific components such as damage, upgrades, etc. 

    AudioSource _audioSource;
    public Health Health { get; private set; } 
    GunItem _gun;
    FollowCam _followCam;
    CaptureClouds _captureClouds;
    PlaneCrosshair _crossHair;
    UpgradeManager _upgradeManager;
    public UpgradeManager Upgrader { get { return _upgradeManager; } }
    //Rigidbody _rb;
    public AdvancedPlaneController Plane { get; private set; }
    PlaneInput _planeInput;
    

    private void Awake()
    {
        _mainCam = Camera.main;
        Plane = GetComponentInChildren<AdvancedPlaneController>();
        _followCam = GetComponentInChildren<FollowCam>();
        _gun = GetComponentInChildren<GunItem>();
        Health = GetComponentInChildren<Health>();
        _audioSource = GetComponent<AudioSource>();
        _upgradeManager = GetComponentInChildren<UpgradeManager>();
        _upgradeManager.GetUpgradableComponents(gameObject);

        _planeGo = Plane.gameObject;
        _planeInput = Plane.Input;
        //_rb = _planeGo.GetComponent<Rigidbody>();
        
        _crossHair = _planeGo.GetComponent<PlaneCrosshair>();
        _gunGo = _gun.gameObject;
        _camGo = _followCam.gameObject;
        _playerCompGo = Health.gameObject;

        _captureClouds = _playerCompGo.GetComponent<CaptureClouds>();

        _captureClouds.ApplySettings(Settings.CloudCaptureRadius);
        Plane.ApplySettings(_settings.PlaneSettings);
        _followCam.ApplySettings(_settings.CameraSettings);
    }
    private void OnEnable()
    {
        EventManager.AddListener<LevelUpEvent>(OnLevelUp);
        EventManager.AddListener<ApplyUpgradeEvent>(OnApplyUpgrade);
        Health.OnDeath += OnDeath;

    }
    private void OnDisable()
    {
        EventManager.RemoveListener<LevelUpEvent>(OnLevelUp);
        EventManager.RemoveListener<ApplyUpgradeEvent>(OnApplyUpgrade);
        Health.OnDeath -= OnDeath;
 

    }
    private void Update()
    {
        if (GameManager.Instance.IsPaused)
            return;

        Plane.HandleInput();
        _crossHair.UpdateCrosshair(_mainCam);

        FireGun(_crossHair.GetFireDirection());
       
        //Maybe update it in the capture clouds class so it can be more easily disabled without causing issues
        _captureClouds.Capture(Plane.transform.position);
        Plane.HandleAudio();

    }
    private void FixedUpdate()
    {
        if (GameManager.Instance.IsPaused)
            return;

        Plane.ApplyInput();
        _followCam.Follow(_planeGo.transform, Plane.CurrentThrottle);
    }

    void OnLevelUp(LevelUpEvent evt)
    {
        Cursor.lockState = CursorLockMode.Confined;
        Cursor.visible = true;
    }    

    void OnApplyUpgrade(ApplyUpgradeEvent evt)
    {
        Cursor.lockState= CursorLockMode.Locked;
        Cursor.visible = false;

    }
    void OnDeath()
    {
        UIManager.Instance.CreditCanvas.SetActive(true);
    }
    void FireGun(Vector3? target = null)
    {
        _gun.AutomaticFire(_planeInput.IsShooting, target);
    }

}
