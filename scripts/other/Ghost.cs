using Godot;
using System;

[GlobalClass]
public partial class Ghost : CharacterBody3D, IDamageable
{
    [Export]
    private MoveComponent moveComponent;
    [Export]
    private VisibilityComponent visibilityComponent;
    [Export]
    private Godot.Collections.Array<Marker3D> patrolPoints = new Godot.Collections.Array<Marker3D>();
    [Export]
    private Godot.Collections.Array<MeshInstance3D> ghostMeshes = new Godot.Collections.Array<MeshInstance3D>();
    [Export]
    private float patrolWait = 1.5f;
    [Export]
    private float attackDistance = 1.4f;
    [Export]
    private float attackInterval = 1.0f;
    [Export]
    private float slowFactor = 0.4f;
    [Export]
    private float slowDuration = 2.5f;
    private float baseSpeed;
    private float patrolTimer;
    private float attackTimer;
    private float slowTimer;
    private Marker3D patrolTarget;
    private bool isSlowed;
    private bool gameEnded;
    private Random random = new Random();

    // присоединение компонент, установка базовой скорости
    public override void _Ready()
    {
        moveComponent = GetNodeOrNull<MoveComponent>("MoveComponent");
        visibilityComponent = GetNodeOrNull<VisibilityComponent>("VisibilityComponent");

        if (moveComponent == null || visibilityComponent == null) GD.Print("Ghost: components not found");

        baseSpeed = moveComponent.GetSpeed();
        ChoosePatrolPoint();
    }

    // Изменение состояний призрака между погоней, просто патрулировнием или атакой
    public override void _Process(double delta)
    {
        if (gameEnded) return;
        UpdateSlow(delta);
        Player player = visibilityComponent.VisiblePlayer as Player;
        
        if (player != null)
    GD.Print("Ghost получил игрока: " + player.Name);

        Node3D damageable = visibilityComponent.VisibleDamageable;

        if (player != null && !player.IsHidden)
        {
            patrolTarget = null;
            moveComponent.SetTarget(player);

            float distance = GlobalPosition.DistanceTo(player.GlobalPosition);

            if (distance <= attackDistance)
            {
                attackTimer += (float)delta;
                if (attackTimer >= attackInterval)
                {
                    attackTimer = 0;
                    if (GameManager.Instance != null) GameManager.Instance.LoseGame();
                    gameEnded = true;
                }
            }
            else attackTimer = 0;
            return;
        }

        if (damageable != null && GodotObject.IsInstanceValid(damageable) && !damageable.IsQueuedForDeletion())
        {
            patrolTarget = null;
            moveComponent.SetTarget(damageable);
            float distance = GlobalPosition.DistanceTo(damageable.GlobalPosition);

            if (distance <= attackDistance)
            {
                attackTimer += (float)delta;
                if (attackTimer >= attackInterval)
                {
                    attackTimer = 0;
                    if (damageable is IDamageable target) target.ReceiveDamage(5f);
                }
            } else attackTimer = 0;
            return;
        } 

        attackTimer = 0f;
        Patrol(delta);
    }

    // если призрака ударили, он замедляется, после чего через некоторое время его скорость возращается в норму
    private void UpdateSlow(double delta)
    {
        if (!isSlowed) return;
        slowTimer -= (float)delta;

        if (slowTimer <= 0)
        {
            isSlowed = false;
            moveComponent.SetSpeed(baseSpeed);
        }
    }

    // если ничего не происходит - призрак ходит по отмеченным точкам
    private void Patrol(double delta)
    {
        if (patrolTarget == null || !GodotObject.IsInstanceValid(patrolTarget))
        {
            patrolTimer += (float)delta;
            if (patrolTimer >= patrolWait)
            {
                patrolTimer = 0;
                ChoosePatrolPoint();
            }
            return;
        }

        float distance = GlobalPosition.DistanceTo(patrolTarget.GlobalPosition);

        if (distance <= 0.8f)
        {
            moveComponent.SetTarget(null);
            patrolTimer += (float)delta;

            if (patrolTimer >= patrolWait)
            {
                patrolTimer = 0;
                ChoosePatrolPoint();
            }
        }
        else moveComponent.SetTarget(patrolTarget);
    }

    // выбор рандомной точки для патрулирования
    private void ChoosePatrolPoint()
    {
        int index = random.Next(patrolPoints.Count);
        patrolTarget = patrolPoints[index];
        moveComponent.SetTarget(patrolTarget);
    }

    // нанесение урона
    public void ReceiveDamage(float damage)
    {
        if (gameEnded) return;

        isSlowed = true;
        slowTimer = slowDuration;
        moveComponent.SetSpeed(baseSpeed * slowFactor);
    }

    // у призрака нет здоровья и умереть он не может. метод-заглушка
    public void Die() {}

    // изменение видимости меша у призрака на всегда видимую игроку
    public void SetAlwaysVisible()
    {
        foreach (MeshInstance3D mesh in ghostMeshes)
        {
            for (int i = 0; i < mesh.Mesh.GetSurfaceCount(); i++)
            {
                Material material = mesh.GetActiveMaterial(i);

                if (material is StandardMaterial3D standardMat)
                {
                    StandardMaterial3D copy = (StandardMaterial3D)standardMat.Duplicate();
                    copy.NoDepthTest = true;
                    mesh.SetSurfaceOverrideMaterial(i, copy);
                }
            }
        }
    }

    // изменение видимости меша на скрытую от игрока
    public void SetHidden()
    {
        foreach (MeshInstance3D mesh in ghostMeshes)
        {
            for (int i = 0; i < mesh.Mesh.GetSurfaceCount(); i++)
            {
                Material material = mesh.GetActiveMaterial(i);

                if (material is StandardMaterial3D standardMat)
                {
                    StandardMaterial3D copy = (StandardMaterial3D)standardMat.Duplicate();
                    copy.NoDepthTest = false;
                    mesh.SetSurfaceOverrideMaterial(i, copy);
                }
            }
        }
    }
}