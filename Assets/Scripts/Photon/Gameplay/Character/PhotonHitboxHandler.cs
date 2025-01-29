using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhotonHitboxHandler : MonoBehaviour
{

    [SerializeField] private HitboxRoot _hitboxRoot;
    [SerializeField] private Hitbox _hitbox;
    [SerializeField] private CapsuleCollider _collider;

    private void Awake()
    {
        _hitbox = GetComponent<Hitbox>();
        _hitboxRoot = GetComponent<HitboxRoot>();
        _collider = GetComponent<CapsuleCollider>();
    }


    public void SetHitbox(CapsuleCollider collider)
    {
        collider.enabled = false;

        _hitbox.Type = HitboxTypes.Capsule;
        _hitbox.Offset = collider.center;
        _hitbox.CapsuleRadius = collider.radius;
        _hitbox.CapsuleExtents = collider.height;

        _hitboxRoot.Offset = collider.center;
        _hitboxRoot.BroadRadius = collider.height * 1.5f;

        _collider.center = collider.center;
        _collider.radius = collider.radius;
        _collider.height = collider.height;
        _collider.material = collider.material;

        Destroy(collider);

    }


}
