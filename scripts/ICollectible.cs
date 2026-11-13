using Godot;
using System;

public interface ICollectible : IInteractable
{
	// Вызывается при подборе объекта
	void OnCollect();
}
