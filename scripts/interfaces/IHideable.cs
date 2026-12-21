using Godot;
using System;

public interface IHideable : IInteractable
{
	// проверяет, что игрок спрятался
	bool IsHide {get;}
	// взод и выход из места пряток
	void Enter(Player player);
	void Exit(Player player);
}
