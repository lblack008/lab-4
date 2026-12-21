using Godot;
using System;

[GlobalClass]
public partial class Player : CharacterBody3D
{
    private float _gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
    [Export]
    private float _speed = 5.0f;
    [Export]
    private float _mouseSensitivity = 0.002f;
    [Export]
    private Godot.Collections.Array<Node> _inventory = new Godot.Collections.Array<Node>();
    private float _damage = 5f;
    private Label _label;
    private RayCast3D _rayCast;
    private RayCast3D _shootRayCast;
    private Camera3D _camera;
    private Node _collider;
    private IInteractable _interactable;
    private IDamageable _damageable;
    private Transform3D _defaultCameraTransform;
    private HidePlace _currentHidingPlace;
    private bool _isLocked;
    private bool _enabled = true;
    public bool IsHidden { get; private set; }
    [Export]
    private int _currentBulletCount = 12;
    private Label _shootLabel;

    // задание курсора, присоединение дочерних узлов, обновление интерфейсов
    public override void _Ready()
    {
        Input.MouseMode = Input.MouseModeEnum.Captured;

        _label = GetNode<Label>("CanvasLayer/CameraLabel");
        _rayCast = GetNode<RayCast3D>("Camera3D/RayCast3D");
        _camera = GetNode<Camera3D>("Camera3D");
        _shootLabel = GetNode<Label>("CanvasLayer/ShootLabel");
        _shootRayCast = GetNode<RayCast3D>("Camera3D/ShootRayCast3D");

        _defaultCameraTransform = _camera.Transform;
        _rayCast.AddException(this);
        _shootRayCast.AddException(this);
        UpdateFireUI();
    }

    // движение игрока
    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity = Velocity;
        velocity.Y -= _gravity * (float)delta;
        Vector2 input = Input.GetVector("left", "right", "forward", "backward");
        Vector3 direction = Transform.Basis * new Vector3(input.X, 0, input.Y);
        velocity.X = direction.X * _speed;
        velocity.Z = direction.Z * _speed;

        if (_isLocked || IsHidden || !_enabled) velocity = Vector3.Zero;

        Velocity = velocity;
        MoveAndSlide();
    }

    // подсказки игроку в зависиомтси от того, где он находится
    public override void _Process(double delta)
    {
        if (IsHidden)
        {
            _label.Text = "Press 'F' to leave";
            return;
        }

        if (_isLocked || !_enabled)
        {
            _label.Text = "";
            return;
        }

        _rayCast.ForceRaycastUpdate();
        _collider = (Node)_rayCast.GetCollider();

        if (_collider != null)
        {
            if (_collider is IInteractable a)
            {
                _interactable = a;
                _label.Text = "Press 'E' to interact";
            }
            else
            {
                _interactable = _collider.GetParentOfType<IInteractable>();

                if (_interactable != null) _label.Text = "Press 'E' to interact";
                else _label.Text = "";
            }
        }
    }

    // взаимодействие игрока с окружающим миром
    public override void _Input(InputEvent @event)
    {
        if (@event.IsActionPressed("restart") && GameManager.Instance.IsGameEnded) GetTree().ReloadCurrentScene();
        if (@event.IsActionPressed("quit")) GetTree().Quit();
        if (@event.IsActionPressed("exit_hide")) if (_currentHidingPlace != null) _currentHidingPlace.Exit(this);

        if (!_enabled || IsHidden) return;

        if (@event is InputEventMouseMotion mouseMotion && !_isLocked)
        {
            RotateY(-mouseMotion.Relative.X * _mouseSensitivity);

            Camera3D camera = GetNode<Camera3D>("Camera3D");
            camera.RotateX(-mouseMotion.Relative.Y * _mouseSensitivity);
            Vector3 cameraRotation = camera.Rotation;
            cameraRotation.X = Mathf.Clamp(cameraRotation.X, Mathf.DegToRad(-70), Mathf.DegToRad(70));
            camera.Rotation = cameraRotation;
        }

        if (@event.IsActionPressed("interact"))
        {
            if (_interactable != null)
            {
                if (_interactable is IHideable hideable)
                {
                    hideable.Enter(this);
                    return;
                }

                _interactable.Interact();

                if (_interactable is IReadable) _isLocked = !_isLocked;
                if (_interactable is ICollectible) _inventory.Add(_interactable as Node);
            }
        }

        if (@event.IsActionPressed("attack") && !_isLocked) Attack(_rayCast);
        if (@event.IsActionPressed("shoot") && !_isLocked) Shoot(_shootRayCast);
    }

    // атака объектов
    private void Attack(RayCast3D rayCast3D)
    {
        rayCast3D.ForceRaycastUpdate();
        Node hitNode = rayCast3D.GetCollider() as Node;

        if (hitNode != null)
        {
            if (hitNode is IDamageable target) target.ReceiveDamage(_damage);
            else
            {
                IDamageable parentTarget = hitNode.GetParentOfType<IDamageable>();
                if (parentTarget != null) parentTarget.ReceiveDamage(_damage);
            }
        }
    }

    // выстрелы
    private void Shoot(RayCast3D rayCast)
    {
        if (_currentBulletCount <= 0) return;
        else
        {
            GD.Print("I'm shooting!");
            _currentBulletCount--;
            UpdateFireUI();

            Attack(rayCast);
        }
    }

    // обновление интерфейса игрока когда он подбирает пули или делает выстрелы
    private void UpdateFireUI()
    {
        _shootLabel.Text = "Bullet count: " + _currentBulletCount;
    }

    // включение или выключение управлением игроком
    public void SetEnabled(bool value)
    {
        _enabled = value;
        if (value && !IsHidden) Input.MouseMode = Input.MouseModeEnum.Captured;
    }

    // изменение состояний, когда игрок прячестся
    public void EnterHiding(HidePlace place, Marker3D enterPoint, Marker3D cameraPoint)
    {
        if (IsHidden) return;

        _currentHidingPlace = place;
        IsHidden = true;
        Velocity = Vector3.Zero;
        GlobalPosition = enterPoint.GlobalPosition;
        _camera.GlobalTransform = cameraPoint.GlobalTransform;
        _interactable = null;
        _label.Text = "Press F to leave";
    }

    // изменение состояний, когда игрок прячестся
    public void ExitHiding(Marker3D exitPoint)
    {
        if (!IsHidden) return;
        GlobalPosition = exitPoint.GlobalPosition;
        Velocity = Vector3.Zero;
        _camera.Transform = _defaultCameraTransform;
        IsHidden = false;
        _currentHidingPlace = null;
        _interactable = null;
        _label.Text = "";
    }

    // добавление пуль. когда игрок их подбирает + обновление интерфейса
    public void AddBullet(int cnt)
    {
        _currentBulletCount += cnt;
        UpdateFireUI();
    }
}
