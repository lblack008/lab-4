using Godot;
using System;

[GlobalClass]
public partial class MoveComponent : Node
{
    // Скорость, радиус остановки, цель и родительская нода
    [Export]
    protected float _speed = 3f;
    [Export]
    protected float _stopRadius = 0.5f;
    protected Node3D _target;
    protected CharacterBody3D _parentNode;

    // Получаем ссылку на родительский CharacterBody3D при инициализации
    public override void _Ready()
    {
        _parentNode = GetParent() as CharacterBody3D;
    }

    // Устанавливает цель для движения
    public void SetTarget(Node3D target)
    {
        this._target = target;
    }

    // Геттер скорости
    public float GetSpeed()
    {
        return _speed;
    }

    // Сеттер скорости
    public void SetSpeed(float speed)
    {
        this._speed = speed;
    }

    // Перемещение каждый кадр
    public override void _PhysicsProcess(double delta)
    {
        if (_target == null || !GodotObject.IsInstanceValid(_target))
        {
            _parentNode.Velocity = Vector3.Zero;
            _parentNode.MoveAndSlide();
            return;
        }

        Move();
    }

    // Вычисляет направление к цели и двигает родительский узел
    private void Move()
    {
        Vector3 distance = _target.GlobalPosition - _parentNode.GlobalPosition;
        Vector3 velocity = Vector3.Zero;

        if (distance.Length() > _stopRadius)
        {
            Vector3 direction = distance.Normalized();

            velocity.X = direction.X * _speed;
            velocity.Z = direction.Z * _speed;
        }

        _parentNode.Velocity = velocity;
        _parentNode.MoveAndSlide();
    }
}
