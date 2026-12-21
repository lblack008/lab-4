using Godot;
using System;

// общий класс для всех мест для пряток
public partial class HidePlace : Node3D, IHideable
{
    [Export]
    protected Marker3D enterPoint;
    [Export]
    protected Marker3D cameraPoint;
    [Export]
    protected Marker3D exitPoint;
    public bool IsHide { get; private set; }

    // заглушка
    public virtual void Interact() {}

    // вход в место пряток
    public virtual void Enter(Player player)
    {
        if (enterPoint == null || cameraPoint == null || exitPoint == null) GD.Print(Name + ": hiding points are not assigned");

        IsHide = true;
        player.EnterHiding(this, enterPoint, cameraPoint);
    }

    // выход из места пряток
    public virtual void Exit(Player player)
    {
        if (!IsHide) return;

        if (exitPoint != null)
        {
            IsHide = false;
            player.ExitHiding(exitPoint);
        }
    }
}
