using Godot;
using System;

[GlobalClass]
public partial class Door : Node3D, IDamageable
{
	// Начальное количество здоровья 
	[Export]
	private float health = 50f;
	// Управляет анимациями открытия, закрытия, уничтожения двери
	[Export]
	private AnimationPlayer animationPlayer;
	// Текущее состояние
	private bool isOpen = false;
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
		health -= damage;
		if (health <= 0) Die();
		else animationPlayer.Play("Hit");
	}

	// Запуск анимации уничтожения
	public void Die()
	{
		animationPlayer.Play("Destroy");
	}
}