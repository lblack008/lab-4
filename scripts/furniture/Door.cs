using Godot;
using System;

[GlobalClass]
public partial class Door : Node3D, IDamageable, IInteractable
{
	// Начальное количество здоровья 
	[Export]
	private float health = 50f;
	// Управляет анимациями открытия, закрытия, уничтожения двери
	[Export]
	private AnimationPlayer animationPlayer;
	// Текущее состояние
	private bool isOpen = false;
	private bool isDestroyed = false;
	public void Interact()
	{
		if (isOpen)
		{
			// Воспроизводит анимацию открытия в обратном направлении
			animationPlayer.PlayBackwards("Open");
			isOpen = false;
		}
		else
		{
			// Воспроизводит анимацию открытия
			animationPlayer.Play("Open");
			isOpen = true;
		}
	}

	// Получение урона
	public void ReceiveDamage(float damage)
	{
		if (isDestroyed) return;

		health -= damage;
		if (health <= 0) Die();
		else animationPlayer.Play("Hit");
	}

	// Запуск анимации уничтожения
	public void Die()
	{
		if (isDestroyed) return;
		isDestroyed = true;
		animationPlayer.Play("Destroy");

		// QueueFree();
	}
}