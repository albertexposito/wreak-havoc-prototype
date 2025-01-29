using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICharacter
{

    public Rigidbody Rigidbody { get; }

    public void InitializeCharacter(IPlayerIdentity playerIdentity);

    public void UpdateCharacter(LocalPlayerGameplayInputData gameplayInputData);


}
