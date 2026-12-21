using System;
using Godot;

[GlobalClass]
public partial class Book : Node3D, IReadable
{
	// Текст, который будет отображаться при открытии книги
	[Export(PropertyHint.MultilineText)]
	private string text;
	// Слой интерфейса с текстом книги
	[Export]
	private CanvasLayer canvasLayer;
	// Текущее состояние двери
	private bool isOpen = false;
	// Показывает текст 
	public void Open()
	{
		canvasLayer.Visible = true;
	}

	// Скрывает текст 
	public void Close()
	{
		canvasLayer.Visible = false;
	}

    public override void _Ready()
    {
        if (canvasLayer != null)
		{
			canvasLayer.Visible = false;
			// Передаёт текст записки в элемент интерфейса
			RichTextLabel label = canvasLayer.GetNode<RichTextLabel>("RichTextLabel");
			label.Text = text;
		}

		else GD.Print("CanvasLayer is null!");
    }

	// Переключает состояние 
	public void Interact()
	{
		if (!isOpen) Open();
		else Close();
		isOpen = !isOpen;
	}
}