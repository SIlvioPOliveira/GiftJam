using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[DefaultExecutionOrder(-100)]
public class EnemyDirector : MonoBehaviour
{
    public static EnemyDirector Instance { get; private set; }

    [SerializeField] private Character player;
    [SerializeField] private int maxAttackers = 1;
    [SerializeField] private float delayBetweenTurns = 0.5f;
    [SerializeField] private float waitDistance = 2.5f;
    [SerializeField] private float laneSpacing = 0.8f;

    private readonly List<EnemyAI> enemies = new();
    private float nextTurnTime;

    public Character Player => player;
    public bool HasTarget => player != null && player.State != CharacterState.Dead;
    public bool HoldTurns { get; set; }

    private void Awake() => Instance = this;
    public void Register(EnemyAI enemy) => enemies.Add(enemy);
    public void Unregister(EnemyAI enemy) => enemies.Remove(enemy);
    public void TurnEnded() => nextTurnTime = Time.time + delayBetweenTurns;

    private void Update()
    {
        if (!HasTarget) return;
        AssignWaitPoints();
        GrantTurn();
    }
    private void GrantTurn()
    {
        if (HoldTurns) return;

        if (Time.time < nextTurnTime || enemies.Count(e => e.HasTurn) >= maxAttackers) return;

        // whoever has waited longest goes next
        EnemyAI next = enemies.Where(e => e.CanTakeTurn).OrderBy(e => e.LastTurnEnd).FirstOrDefault();
        if (next == null) return;

        next.StartTurn();
        nextTurnTime = Time.time + delayBetweenTurns;
    }

    private void AssignWaitPoints()
    {
        var waiting = enemies.Where(e => !e.HasTurn && !e.IsDead)
                             .OrderBy(e => e.transform.position.x).ToList();

        // split them between both sides of the player
        int onLeft = waiting.Count(e => e.transform.position.x < player.transform.position.x);
        int leftCount = Mathf.Clamp(onLeft, waiting.Count / 2, (waiting.Count + 1) / 2);

        Place(waiting.Take(leftCount), -1);
        Place(waiting.Skip(leftCount), 1);
    }
    private void Place(IEnumerable<EnemyAI> group, int side)
    {
        var lanes = group.OrderBy(e => e.transform.position.y).ToList();
        for (int i = 0; i < lanes.Count; i++)
        {
            float depth = (i - (lanes.Count - 1) * 0.5f) * laneSpacing;
            lanes[i].WaitPoint = player.transform.position + new Vector3(side * waitDistance, depth, 0f);
        }
    }
}
