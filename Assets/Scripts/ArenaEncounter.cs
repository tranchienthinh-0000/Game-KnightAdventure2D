using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class ArenaEncounter : MonoBehaviour
{
    [SerializeField] private List<ArenaGate> gates = new List<ArenaGate>();
    [SerializeField] private List<EnemyPatrol> enemies = new List<EnemyPatrol>();
    [SerializeField] private string encounterName = "Encounter";
    [SerializeField] private int rewardHealAmount = 1;

    private bool started;
    private bool completed;
    private int livingEnemies;

    public void Setup(List<ArenaGate> encounterGates, List<EnemyPatrol> encounterEnemies, string label, int healReward = 1)
    {
        gates = encounterGates;
        enemies = encounterEnemies;
        encounterName = label;
        rewardHealAmount = Mathf.Max(0, healReward);

        foreach (EnemyPatrol enemy in enemies)
        {
            if (enemy == null)
            {
                continue;
            }

            enemy.AssignEncounter(this);
            enemy.gameObject.SetActive(false);
        }

        foreach (ArenaGate gate in gates)
        {
            if (gate != null)
            {
                gate.SetOpen(true);
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (started || other.GetComponentInParent<PlayerController>() == null)
        {
            return;
        }

        started = true;
        livingEnemies = 0;

        foreach (ArenaGate gate in gates)
        {
            if (gate != null)
            {
                gate.SetOpen(false);
            }
        }

        foreach (EnemyPatrol enemy in enemies)
        {
            if (enemy == null)
            {
                continue;
            }

            enemy.gameObject.SetActive(true);
            livingEnemies++;
        }

        KnightGameManager.Instance?.SetStatus($"Khu {encounterName}: ha het quai de mo cua.");
        if (livingEnemies == 0)
        {
            CompleteEncounter();
        }
    }

    public void NotifyEnemyDefeated(EnemyPatrol enemy)
    {
        if (!started || completed)
        {
            return;
        }

        livingEnemies = Mathf.Max(0, livingEnemies - 1);
        if (livingEnemies == 0)
        {
            CompleteEncounter();
        }
    }

    private void CompleteEncounter()
    {
        completed = true;

        foreach (ArenaGate gate in gates)
        {
            if (gate != null)
            {
                gate.SetOpen(true);
            }
        }

        if (rewardHealAmount > 0)
        {
            KnightAdventureBootstrapper.CreateHealingPickup(transform.parent, $"Heal_{encounterName}", transform.position + Vector3.up * 0.5f, rewardHealAmount);
            KnightGameManager.Instance?.SetStatus($"Khu {encounterName} da xong. Roi tim hoi mau.");
            return;
        }

        KnightGameManager.Instance?.SetStatus($"Khu {encounterName} da xong. Di tiep.");
    }
}
