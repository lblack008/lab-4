using Godot;
using System;

public interface IDamageable 
{
	// Получение урона
	void ReceiveDamage(float damage);
	// Уничтожение объекта
	void Die();
}
