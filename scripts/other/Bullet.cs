using Godot;
using System;

[GlobalClass]
public partial class Bullet : StaticBody3D, IInteractable
{
	[Export]
    private int _bulletCount = 5;

    // Игрок подбирает пули
    public void Interact()
    {
        OnCollect();
    }

    // Пополняет количество пуль игрока
    public void OnCollect()
    {
        Player player = GetTree().GetFirstNodeInGroup("Player") as Player;
        player.AddBullet(_bulletCount);

        QueueFree();
    }
}
