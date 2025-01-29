using Fusion;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class PhotonHealthHandler : NetworkBehaviour, IHealthHandler
{

    public UnityEvent<int, int> OnHealthChanged => _onHealthChanged;
    [SerializeField] private UnityEvent<int, int> _onHealthChanged;

    // Damage data of the killing hit
    public UnityEvent<DamageData> OnEntityDied => _onEntityDied;
    [SerializeField] private UnityEvent<DamageData> _onEntityDied;

    private bool _isCharacterDead;

    [Networked] public int MaxHealth { get; set; }
    [Networked] public int CurrentHealth { get; set; }

    public bool IsCharacterDead => _isCharacterDead;

    public void SetMaxHealth(int maxHealth)
    {
        MaxHealth = maxHealth;

        _onHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void SetCurrentHealth(int currentHealth)
    {
        CurrentHealth = currentHealth;

        _onHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void RestoreHealth()
    {
        CurrentHealth = MaxHealth;

        _onHealthChanged?.Invoke(CurrentHealth, MaxHealth);
    }

    public void DealDamage(DamageData damageData)
    {
        CurrentHealth -= damageData.damageAmount;

        _onHealthChanged?.Invoke(CurrentHealth, MaxHealth);

        if (CurrentHealth <= 0)
            _onEntityDied?.Invoke(damageData);
    }

    #region NETWORK HEALTH CHANGES



    #endregion NETWORK HEALTH CHANGES

}
