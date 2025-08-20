using UnityEngine;

public class IdleState : IState
{
    public void Enter(PlayerProperties _playerData)
    {
        Debug.Log("Idle state'e geçildi ");
    }

    public void Exit(PlayerProperties _playerData)
    {
        Debug.Log("Idle stateden çikildi ");
    }
    
    public void Update(PlayerProperties _playerData)
    {
        if (_playerData._isRunning)
        {
            _playerData.ChangeState(_playerData._walkState);
        }
    }
}
