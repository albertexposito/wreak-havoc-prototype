using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PhotonCharacter : NetworkBehaviour, ICharacter
{

    [SerializeField] protected BasePlayerCharacter _baseCharacter;

    public Rigidbody Rigidbody { get => _rb; }
    protected Rigidbody _rb;

    // TODO: This should be an IHitboxHandler
    private PhotonHitboxHandler _hitboxHandler;

    private BaseCharacterController _characterController;

    protected virtual void Awake()
    {
        _rb = GetComponent<Rigidbody>();
        _characterController = GetComponentInChildren<BaseCharacterController>();
        _hitboxHandler = GetComponent<PhotonHitboxHandler>();
    }

    public void InitializeCharacter(IPlayerIdentity playerIdentity)
    {
        //_baseCharacter.InitializePlayer(playerIdentity, this);

        // Hitbox set up
        _hitboxHandler.SetHitbox(_baseCharacter.hitbox);

        _characterController.Initialize(_rb);

    }

    public void UpdateCharacter(LocalPlayerGameplayInputData gameplayInputData)
    {
        // TODO use state machine logic


        _characterController.PerformMovement(gameplayInputData.movementInput, gameplayInputData.rotationInput, Runner.DeltaTime);

    }
}
