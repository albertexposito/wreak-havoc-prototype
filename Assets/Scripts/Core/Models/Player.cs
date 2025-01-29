using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour, IPlayerIdentity
{
    public string id;

    public string PlayerName { get => _playerName; set => _playerName = value; }
    private string _playerName;

    public int PlayerIndex { get => _playerIndex; set => _playerIndex = value; }
    private int _playerIndex = -1;

    public bool IsReady => throw new NotImplementedException();


    public PlayerInput PlayerInput { get => _playerInput; }
    private PlayerInput _playerInput;

    public BasePlayerCharacter CurrentCharacter { get => _currentCharacter; }
    private BasePlayerCharacter _currentCharacter;

    public event Action<string> OnNameChanged;

    public int CurrentLives { get => _lives; }

    PhotonCharacter IPlayerIdentity.CurrentCharacter => throw new NotImplementedException();

    public event Action<Player> OnPlayerDied;
    public event Action<int, IPlayerIdentity> OnPlayerLivesChange;
    public event Action<bool> OnReadyStateChanged;

    private int _lives;
    

    public bool IsSamePlayerInput(PlayerInput playerInput) => _playerInput == playerInput;

    private void Awake()
    {
        _playerInput = GetComponent<PlayerInput>();
    }

    public void SetCharacter(BasePlayerCharacter character)
    {
        if(_currentCharacter != null)
        {
            Debug.LogWarning($"[Player] - The player '{PlayerName}' already has a character assigned");
            return;
        }


        _currentCharacter = character;

        character.InitializePlayer(this);
    }

    #region LIVE STOCKS METHODS
    public void SetLives(int lives)
    {
        _lives = lives;
        OnPlayerLivesChange?.Invoke(_lives, this);
    }
    public void LoseLive()
    {
        _lives--;
        OnPlayerLivesChange?.Invoke(_lives, this);

        if (_lives == 0)
            OnPlayerDied?.Invoke(this);

    }

    public void SetCharacter(PhotonCharacter character)
    {
        throw new NotImplementedException();
    }
    #endregion

}