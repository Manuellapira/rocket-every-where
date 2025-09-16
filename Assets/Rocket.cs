using UnityEngine;

public class Rocket : MonoBehaviour
{
    [Header("Rocket")]
    public float speed = 8f;
    public float lifetime = 7f;

    private Vector2 _moveDir = Vector2.right;
    private float _prefabRotationOffset;
    private bool _initialized;

    void Awake()
    {
        // When instantiated, this reads the prefab's saved rotation (Z) to use as offset
        _prefabRotationOffset = transform.rotation.eulerAngles.z;
    }

    // Call this after Instantiate to set direction
    public void SetDirection(Vector2 dir)
    {
        if (dir.sqrMagnitude == 0f) dir = Vector2.right;
        _moveDir = dir.normalized;

        float angle = Mathf.Atan2(_moveDir.y, _moveDir.x) * Mathf.Rad2Deg;
        // Apply angle + prefab offset so sprite orientation in prefab decides base rotation
        transform.rotation = Quaternion.Euler(0f, 0f, angle + _prefabRotationOffset);

        _initialized = true;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        if (!_initialized) return;
        transform.position += (Vector3)(_moveDir * (speed * Time.deltaTime));
    }
}