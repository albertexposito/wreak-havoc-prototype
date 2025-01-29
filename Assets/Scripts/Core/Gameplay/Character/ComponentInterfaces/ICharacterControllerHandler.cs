using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICharacterControllerHandler
{
    public void PerformMovement(Vector2 movementDirection, Vector2 rotationDirection);

}
