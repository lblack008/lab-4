using Godot;
using System;

public interface IDamageable : IInteractable
{
	// Получение урона
	void ReceiveDamage(float damage);
	// Уничтожение объекта
	void Die();
}
