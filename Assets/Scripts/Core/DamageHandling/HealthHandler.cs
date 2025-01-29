using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class HealthHandler : MonoBehaviour, IHealthHandler
{

    public UnityEvent<int, int> OnHealthChanged => _onHealthChanged;
    [SerializeField] private UnityEvent<int, int> _onHealthChanged;

    // Damage data of the killing hit
    public UnityEvent<DamageData> OnEntityDied => _onEntityDied;
    [SerializeField] private UnityEvent<DamageData> _onEntityDied;

    private bool _isCharacterDead;

    public int MaxHealth { get => _maxHealth; }
    [SerializeField][Min(1)] private int _maxHealth;

    public int CurrentHealth { get => _currentHealth; }



    public bool IsCharacterDead => _isCharacterDead;

    private int _currentHealth;


    public void SetMaxHealth(int maxHealth)
    {
        _maxHealth = maxHealth;

        _onHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    public void SetCurrentHealth(int currentHealth)
    {
        _currentHealth = currentHealth;

        _onHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    public void RestoreHealth()
    {
        _currentHealth = _maxHealth;

        _onHealthChanged?.Invoke(_currentHealth, _maxHealth);
    }

    public void DealDamage(DamageData damageData)
    {
        _currentHealth -= damageData.damageAmount;

        _onHealthChanged?.Invoke(_currentHealth, _maxHealth);

        if (_currentHealth <= 0)
            _onEntityDied?.Invoke(damageData);
    }


}
