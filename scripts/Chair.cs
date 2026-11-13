using Godot;
using System;

[GlobalClass]
public partial class Chair : StaticBody3D, IDamageable
{
	// Начальное количество здоровья 
	[Export]
	private float health = 10f;
	// Проигрыватель анимаций получения урона и уничтожения
	[Export]
	AnimationPlayer animationPlayer;

	// Заглушка
	public void Interact()
	{
	}

	// Получение урона
	public void ReceiveDamage(float damage)
	{
		health -= damage;
		if (health <= 0) Die();
		else animationPlayer.Play("Hit");
	}

	// Запускает анимацию уничтожения
	public void Die()
	{
		animationPlayer.Play("Destroy");
	}
}