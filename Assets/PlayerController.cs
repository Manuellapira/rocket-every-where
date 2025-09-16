using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 5f;
    private Vector3 _moveDir;

    [Header("Rockets")]
    public GameObject rocketPrefab;   // assign prefab in Inspector
    public float fireInterval = 2f;   // delay between volleys
    public int baseDirections = 4;    // start at 4 rockets
    public int maxPowerLevel = 3;     // caps doubling progression

    private int _powerLevel ;       // starts at 0 (4 rockets)
    private float _fireTimer;
    private Vector3 _rocketPrefabScale;

    void Start()
    {
        if (rocketPrefab != null)
            _rocketPrefabScale = rocketPrefab.transform.localScale;
    }

    void Update()
    {
        HandleMovement();

        // Timer for rocket firing
        _fireTimer += Time.deltaTime;
        if (_fireTimer >= fireInterval)
        {
            FireRockets();
            _fireTimer = 0f;
        }
    }

    void HandleMovement()
    {
        float moveX = Input.GetAxisRaw("Horizontal"); // A/D or Left/Right
        float moveY = Input.GetAxisRaw("Vertical");   // W/S or Up/Down

        _moveDir = new Vector3(moveX, moveY, 0f);

        if (_moveDir.magnitude > 0.1f)
        {
            transform.position += _moveDir.normalized * (moveSpeed * Time.deltaTime);
        }
    }

    void FireRockets()
    {
        if (rocketPrefab == null) return;

        int rocketCount = baseDirections * (1 << _powerLevel); // doubles each pickup
        float angleStep = 360f / rocketCount;

        for (int i = 0; i < rocketCount; i++)
        {
            float angleDeg = i * angleStep;
            float angleRad = angleDeg * Mathf.Deg2Rad;

            float x = Mathf.Cos(angleRad);
            float y = Mathf.Sin(angleRad);
            Vector2 dir = new Vector2(x, y).normalized;

            GameObject r = Instantiate(rocketPrefab, transform.position, Quaternion.identity);
            r.transform.localScale = _rocketPrefabScale;

            Rocket rocket = r.GetComponent<Rocket>();
            if (rocket != null) rocket.SetDirection(dir);
        }
    }

    public void IncreasePowerLevel()
    {
        _powerLevel = Mathf.Min(_powerLevel + 1, maxPowerLevel);
        Debug.Log("Power level increased to " + _powerLevel);
    }
}
