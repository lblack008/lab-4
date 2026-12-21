using Godot;
using System;
using System.Linq.Expressions;

[GlobalClass]
public partial class VisibilityComponent : Area3D
{
    [Export]
    public float UpdateTime = 0.1f;
    private Node3D parentNode;
    private Godot.Collections.Array<Node3D> detectedBodies = new Godot.Collections.Array<Node3D>();
    private double updateTimer;
    public Node3D VisiblePlayer { get; private set; }
    public Node3D VisibleDamageable { get; private set; }

    // Подключает сигналы входа/выхода
    public override void _Ready()
    {
        parentNode = GetParent() as Node3D;
        BodyEntered += OnBodyEntered;
        BodyExited += OnBodyExited;
    }

    private void OnBodyEntered(Node3D body)
    {

        if (body == null || body == parentNode) return;
        Node3D candidate = FindTargetNode(body);

        if (candidate == null) return;
        if (candidate != parentNode && !candidate.IsInGroup("Enemy"))
        {
            if (!detectedBodies.Contains(body)) detectedBodies.Add(body);
        }
    }

    // Удаляет тело из списка при выходе из зоны
    private void OnBodyExited(Node3D body)
    {
        detectedBodies.Remove(body);
    }

    // Поднимается по дереву узлов вверх, чтобы найти игрока или разрушаемый объект
    private Node3D FindTargetNode(Node3D body)
    {
        Node current = body;
        while (current != null)
        {
            if (current is Player) return current as Node3D;
            if (current is IDamageable) return current as Node3D;
            
            current = current.GetParent();
        }
        return null;
    }

    // Периодически проверяет видимость и выбирает ближайшего игрока или разрушаемый объект
    public override void _Process(double delta)
    {
        updateTimer += delta;
        if (updateTimer < UpdateTime) return;
        GD.Print($"Обнаруженных тел: {detectedBodies.Count}");

        updateTimer = 0;

        Node3D closestPlayer = null;
        Node3D closestDamageable = null;

        float playerDistance = float.MaxValue;
        float damageableDistance = float.MaxValue;

        for (int i = detectedBodies.Count - 1; i >= 0; i--)
        {
            Node3D body = detectedBodies[i];
            if (!GodotObject.IsInstanceValid(body))
            {
                detectedBodies.RemoveAt(i);
                continue;
            }

            Node3D candidate = FindTargetNode(body);

            if (candidate == null) continue;
            if (candidate is Player player && player.IsHidden) continue;

            if (HasWall(candidate))
            {
                float distance = parentNode.GlobalPosition.DistanceTo(candidate.GlobalPosition);

                if (candidate is Player)
                {
                    if (distance < playerDistance)
                    {
                        playerDistance = distance;
                        closestPlayer = candidate;
                    }
                }
                else if (candidate is IDamageable)
                {
                    if (distance < damageableDistance)
                    {
                        damageableDistance = distance;
                        closestDamageable = candidate;
                    }
                }
            }
        }

        VisiblePlayer = closestPlayer;
        VisibleDamageable = closestDamageable;
    }
    
    private bool HasWall(Node3D candidate)
    {
        Vector3 from = parentNode.GlobalPosition + Vector3.Up * 1.2f;
        Vector3 to = candidate.GlobalPosition + Vector3.Up * 1.2f;

        PhysicsRayQueryParameters3D query =
            PhysicsRayQueryParameters3D.Create(from, to);

        query.CollisionMask = uint.MaxValue;
        query.CollideWithBodies = true;
        query.CollideWithAreas = false;

        Godot.Collections.Array<Rid> exclude =
            new Godot.Collections.Array<Rid>();

        // Исключаем все физические тела самого призрака
        void AddRids(Node node)
        {
            if (node is CollisionObject3D collisionObject)exclude.Add(collisionObject.GetRid());

            foreach (Node child in node.GetChildren()) AddRids(child);
        }

        AddRids(parentNode);
        query.Exclude = exclude;

        var hit = GetWorld3D().DirectSpaceState.IntersectRay(query);
        if (hit.Count == 0) return true;

        Node hitNode = hit["collider"].AsGodotObject() as Node;
        Node current = hitNode;

        while (current != null)
        {
            if (current == candidate) return true;
            current = current.GetParent();
        }

        return false;
    }
}
