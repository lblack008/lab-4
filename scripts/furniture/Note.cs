using Godot;
using System;

[GlobalClass]
public partial class Note : StaticBody3D, IReadable, ICollectible
{
	// Текст записки
	[Export]
	private string _text;
	// Слой интерфейса, на котором отображается текст записки
	[Export]
	CanvasLayer canvasLayer;
	// Показывает, открыта ли записка
	private bool isOpen;

	// Вызывается при запуске игры
    public override void _Ready()
    {
        if (canvasLayer != null)
		{
			canvasLayer.Visible = false;
			RichTextLabel label = canvasLayer.GetNode<RichTextLabel>("RichTextLabel");
			label.Text = _text;
		}
		else GD.Print("CanvasLayer non-existent!");
    }

	// Открытие/закрытие записки
	public void Interact()
	{
		if (!isOpen) Open();
		else Close();
		isOpen = !isOpen;
	}

	// Открытие записки
	public void Open()
	{
		canvasLayer.Visible = true;
	}

	// Закрытие записки
	public void Close()
	{
		canvasLayer.Visible = false;
		OnCollect();
	}

	// Удаление записки после подбора
	public void OnCollect()
	{
		GameManager.Instance.CollectNote();
		QueueFree();
	}
}