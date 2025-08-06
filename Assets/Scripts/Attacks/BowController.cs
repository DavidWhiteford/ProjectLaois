using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BowController : MonoBehaviour
{
    public GameObject _arrow;
    public float LaunchingForce;
    public Transform _arrowSpawnPos;
    public bool _bowEquipped;
    public Camera _playerCamera;
    public Animator _animator;
    // Start is called before the first frame update
    void Start()
    {
        _bowEquipped = true;
        _animator = GetComponent<Animator>();
    }

    public void SetBowEquipped(bool t_bowEquipped)
    {
        _bowEquipped=t_bowEquipped;
    }

    // Update is called once per frame
    void Update()
    {
        if (_bowEquipped)
        {
            Vector2 bowPos = transform.position;
            Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 dir = mousePos - bowPos;
            transform.right = dir;
            if (Input.GetMouseButtonUp(0))
            {
                _animator.SetBool("IsFiring", true);
            }
        }
    }

    void ShootArrow()
    {
        GameObject arrowSpawned = Instantiate(_arrow, _arrowSpawnPos.position, _arrowSpawnPos.rotation);
        arrowSpawned.GetComponent<Rigidbody2D>().velocity = transform.right * LaunchingForce;
    }
}
