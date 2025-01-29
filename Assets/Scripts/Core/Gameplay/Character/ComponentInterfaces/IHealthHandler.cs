using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public interface IHealthHandler
{

    // EVENTS
    public UnityEvent<int, int> OnHealthChanged { get; }

    // Damage data of the killing hit
    public UnityEvent<DamageData> OnEntityDied { get; }

    // PROPERTIES
    public int MaxHealth { get; }
    public int CurrentHealth { get; }
    public bool IsCharacterDead { get; }


    // METHODS
    void SetMaxHealth(int maxHealth);

    void SetCurrentHealth(int currentHealth);

    void RestoreHealth();

    void DealDamage(DamageData damageData);

}
