using Fusion;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class PhotonGameplayController : NetworkBehaviour
{

    private PhotonSessionInfoController _sessionInfoController;
    private List<PhotonPlayerIdentity> _playerList;
    private PhotonPlayerIdentity _localPlayerIdentity;

    public override void Spawned()
    {
        _sessionInfoController = FindObjectOfType<PhotonSessionInfoController>();
        _playerList = _sessionInfoController.PlayerIdentityByPlayerRef.Values.ToList();

        _localPlayerIdentity = _sessionInfoController.LocalPlayerIdentity;
    }

    public override void FixedUpdateNetwork()
    {
        Debug.Log("[PHOTON][PREDICTION] - Fixed update network is running!");

        if (Runner.IsServer)
            ServerLogic();
        else
            ClientPredictionLogic();
    }

    private void ServerLogic()
    {
        ProcessPlayerInputs();
    }

    private void ClientPredictionLogic()
    {
        ProcessLocalPlayerInput();
    }

    private void ProcessPlayerInputs()
    {
        foreach (PhotonPlayerIdentity player in _playerList)
        {
            if(player.CurrentCharacter != null)
                player.GetInputForPlayerIdentityAndUpdateCharacter();
        }
    }

    private void ProcessLocalPlayerInput()
    {
        _localPlayerIdentity.PerformLocalPlayerPrediction(PhotonInputHandler.LocalPlayerGameplayInputData);
    }

}
