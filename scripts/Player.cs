using Godot;
using System;

[GlobalClass]
public partial class Player : CharacterBody3D
{
    // Гравитация
    private float gravity = ProjectSettings.GetSetting("physics/3d/default_gravity").AsSingle();
    [Export]
    // Скорость 
    private float Speed = 5.0f;
    [Export]
    // Чувствительность поворота камеры и персонажа к движению мыши
    private float MouseSensitivity = 0.002f;
    [Export]
    // Список объектов, которые игрок подобрал
    private Godot.Collections.Array<Node> Inventory = new Godot.Collections.Array<Node>();
    // Урон
    private float damage = 5f;
    // Надпись интерфейса с подсказкой о доступном взаимодействии
    private Label label;
    // Луч, определяющий объект перед игроком
    private RayCast3D rayCast;
    // Блокирует управление и атаку пока открыта записка или книга
    private bool isLocked = false;
    // Узел, в который попал луч RayCast3D
    private Node collider;
    // Интерфейс текущего объекта, с которым игрок может взаимодействовать
    private IInteractable interactable;

    public override void _Ready()
    {
        // Захватывает курсор мыши для управления обзором
        Input.MouseMode = Input.MouseModeEnum.Captured;
        // Получает элемент интерфейса для вывода подсказок
        label = GetNode<Label>("CanvasLayer/CameraLabel");
        // Получает луч, направленный из камеры вперёд
        rayCast = GetNode<RayCast3D>("Camera3D/RayCast3D");
    }

    public override void _PhysicsProcess(double delta)
    {
        Vector3 velocity = Velocity;
        velocity.Y -= gravity * (float)delta;

        // Считывает направление движения с клавиатуры.
        Vector2 input = Input.GetVector("left", "right", "forward", "backward");
        Vector3 movementDirection = Transform.Basis * new Vector3(input.X, 0, input.Y);
        velocity.X = movementDirection.X * Speed;
        velocity.Z = movementDirection.Z * Speed;

        if (isLocked) velocity = Vector3.Zero;
        
        Velocity = velocity;
        // Выполняет физическое перемещение с учёто столкновений
        MoveAndSlide();
    }

    public override void _Process(double delta)
    {
        rayCast.ForceRaycastUpdate();
        collider = (Node)rayCast.GetCollider();

        if (collider != null)
        {
            if (collider is IInteractable a) {
                label.Text = $"Press 'E' to interact with {collider.Name}";
                interactable = a;
            }
            else
            {
                interactable = collider.GetParentOfType<IInteractable>();
                if (interactable != null) label.Text = "Press 'E' to interact";
                else label.Text = "";
            }
        }
    }

    public override void _Input(InputEvent @event)
    {
        // Поворот персонажа и камеры выполняется только при движении мыши и разблокированном управлении.
        if (@event is InputEventMouseMotion mouseMotion && !isLocked)
        {
            RotateY(-mouseMotion.Relative.X * MouseSensitivity);

            Camera3D camera = GetNode<Camera3D>("Camera3D");
            camera.RotateX(-mouseMotion.Relative.Y * MouseSensitivity);
            Vector3 cameraRotation = camera.Rotation;
            cameraRotation.X = Mathf.Clamp(cameraRotation.X, Mathf.DegToRad(-70), Mathf.DegToRad(70));
            camera.Rotation = cameraRotation;
        }

        // Завершает игру при нажатии назначенной клавиши выхода.
        if (@event.IsActionPressed("quit")) GetTree().Quit();

        if (interactable != null)
        {
            Node node = interactable as Node;

            if (@event.IsActionPressed("interact"))
            {
                interactable.Interact();
                if (interactable is IReadable)
                {
                    GD.Print("Can be read!");
                    if (isLocked) isLocked = false;
                    else isLocked = true;
                }

                if (interactable is ICollectible o) Inventory.Add(interactable as Node);
            }
            if (@event.IsActionPressed("attack") && !isLocked)
            {
                GD.Print("Trying to attack");
                if (interactable is IDamageable d)
                {
                    GD.Print("Can be damaged");
                    d.ReceiveDamage(damage);
                }
            }
        }
    }
}