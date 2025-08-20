using System.Collections.Generic;
using UnityEngine;

public class PlayerProperties : MonoBehaviour
{
    public static PlayerProperties Instance { get; private set; }

    [Header("PlayerProperties")]
    public float _speed;
    public float _jumpSpeed;

    [Header("PlayerInventory")]
    public List<string> _inventory;

    [Header("Variables")]
    public Vector2 _moveDirection;

    [Header("Components")]
    public Rigidbody _rb;
    public Animator _animator;

    [Header("Bools")]
    public bool _isRunning;

    [Header("States")]
    public IState _currentState;
    public IState _idleState;
    public IState _walkState;



    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        _idleState = new IdleState();
        _walkState = new WalkState();
        _currentState = _idleState;

    }

    void Start()
    {

    }

    void Update()
    {
        _currentState.Update(this);
    }

    #region Functions

    public void ChangeState(IState newState)
    {
        _currentState.Exit(this);
        _currentState = newState;
        _currentState.Enter(this);
    }

    #endregion
}
