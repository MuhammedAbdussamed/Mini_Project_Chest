using UnityEngine;

public class WalkState : IState
{
    public void Enter(PlayerProperties _playerData)
    {
        Debug.Log("walk state'e geçildi ");
    }

    public void Exit(PlayerProperties _playerData)
    {
        Debug.Log("walk stateden çikildi ");
    }

    public void Update(PlayerProperties _playerData)
    {
        Run(_playerData);

        if (!_playerData._isRunning)
        {
            _playerData.ChangeState(_playerData._idleState);
        }
    }

    void Run(PlayerProperties _playerData)
    {
        _playerData._rb.linearVelocity = new Vector3(_playerData._moveDirection.x, _playerData._rb.linearVelocity.y, _playerData._moveDirection.y) * _playerData._speed;
    }
}
