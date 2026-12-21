using Godot;
using System;

public static class NodeExtensions
{
    // Поднимается по дереву родителей и возвращает первого родителя указанного типа
    // Если подходящий родитель не найден, возвращает null
    public static T GetParentOfType<T>(this Node node) where T : class
    {
        Node current = node.GetParent();

        while (current != null)
        {
            if (current is T typedParent)
            {
                return typedParent;
            }
            current = current.GetParent();
        }

        return null;
    }
}