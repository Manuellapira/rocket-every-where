using UnityEngine;

public class PowerUp : MonoBehaviour
{
    public float pickupRadius = 1f;
    private Vector3 _prefabScale;
    private Transform _playerTransform;
    private PlayerController _playerController;

    void Start()
    {
        _prefabScale = transform.localScale;

        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            _playerTransform = p.transform;
            _playerController = p.GetComponent<PlayerController>();
        }
    }

    void Update()
    {
        if (_playerTransform == null)
        {
            GameObject p = GameObject.FindWithTag("Player");
            if (p != null)
            {
                _playerTransform = p.transform;
                _playerController = p.GetComponent<PlayerController>();
            }
            else
            {
                return;
            }
        }

        float dist = Vector2.Distance(_playerTransform.position, transform.position);
        if (dist <= pickupRadius)
        {
            if (_playerController != null)
            {
                _playerController.IncreasePowerLevel();
            }
            Destroy(gameObject);
        }
    }

    // optional helper to re-apply prefab scale after spawn
    public void EnforcePrefabScale()
    {
        transform.localScale = _prefabScale;
    }
}