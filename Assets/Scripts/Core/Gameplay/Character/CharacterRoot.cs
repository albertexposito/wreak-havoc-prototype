//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;

//public abstract class CharacterRoot : MonoBehaviour
//{

//    [SerializeField] protected BasePlayerCharacter _baseCharacter;

//    public Rigidbody Rigidbody { get => _rb; }
//    protected Rigidbody _rb;

//    protected virtual void Awake()
//    {
//        _rb = GetComponent<Rigidbody>();
//    }

//    public virtual void InitializeCharacter(IPlayerIdentity playerIdentity)
//    {
//        // _baseCharacter.InitializePlayer(playerIdentity, this);
//    }

//    public virtual void UpdateInput(LocalPlayerGameplayInputData gameplayInputData)
//    {

//    }

//}
