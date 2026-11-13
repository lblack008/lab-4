using Godot;
using System;

public interface IReadable : IInteractable
{
	// Закрывает отображаемое содержимое
	void Close();
	// Открывает содержимое объекта
	void Open();
}