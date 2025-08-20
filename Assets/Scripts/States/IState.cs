using UnityEngine;

public interface IState
{
    void Enter(PlayerProperties _playerData);
    void Exit(PlayerProperties _playerData);
    void Update(PlayerProperties _playerData);
}
