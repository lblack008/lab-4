using Godot;
using System;

[GlobalClass]
public partial class GameManager : Node
{
    public static GameManager Instance { get; private set; }
    [Export]
    private Label noteCounter;
    [Export]
    private Control endPanel;
    [Export]
    private Label endMessage;
    [Export]
    private int requiredNotes = 8;
    private int collectedNotes;
    public bool IsGameEnded { get; private set; }

    // Инициализация в начале игры + метод скрывает панель финала и обновляет счётчик записок
    public override void _Ready()
    {
        Instance = this;
        if (endPanel != null) endPanel.Visible = false;
        UpdateCounter();
    }

    // Увеличивает счётчик собранных записок и проверяет условие победы
    public void CollectNote()
    {
        collectedNotes++;
        UpdateCounter();
        if (collectedNotes >= requiredNotes) WinGame();
    }

    // Обновляет текст счётчика записок на экране
    private void UpdateCounter()
    {
        if (noteCounter != null) noteCounter.Text = "Notes: " + collectedNotes + "/" + requiredNotes;
    }

    // Завершает игру победой
    public void WinGame()
    {
        EndGame("YOU WIN");
    }

    // Завершает игру поражением
    public void LoseGame()
    {
        EndGame("GAME OVER");
    }

    // Показывает экран конца игры, освобождает курсор и отключает управление игроком
    private void EndGame(string message)
    {
        if (IsGameEnded) return;
        IsGameEnded = true;
        if (endPanel != null) endPanel.Visible = true;
        if (endMessage != null) endMessage.Text = message;

        Input.MouseMode = Input.MouseModeEnum.Visible;
        GetTree().CallGroup("Player", "SetEnabled", false);
    }
}
