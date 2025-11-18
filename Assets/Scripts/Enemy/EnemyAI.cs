using NUnit.Framework;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

public class EnemyAI : MonoBehaviour
{
    public Animator animator;

    public Transform player;
    public NavMeshAgent agent;

    public float attackRange = 4f;
    public float chaseSpeed = 5.0f;

    public List<Transform> waypointsList = new List<Transform>();

    public float detectionAreaRadius = 10f;
    public float health = 100.0f;
    void Start()
    {
        Vector3 firstPosition = waypointsList[Random.Range(0, waypointsList.Count)].position;
        agent.SetDestination(firstPosition);
    }

    void Update()
    {
        // Transition to AnimationStates //
        float distanceFromPlayer = Vector3.Distance(player.position, transform.position);
        animator.SetFloat("DistanceToPlayer", distanceFromPlayer);
        animator.SetFloat("Health", health);
        // Attack snd Chase Player //
        if (distanceFromPlayer <= attackRange)
        {
            agent.isStopped = true;
        }
        else if (distanceFromPlayer <= detectionAreaRadius)
        {
            agent.isStopped = false;
            agent.speed = chaseSpeed;
            agent.SetDestination(player.position);
        }
        else
        {
            // Change WayPoints //
            if (!agent.pathPending && agent.remainingDistance <= agent.stoppingDistance + 0.1f)
            {
                agent.isStopped = false;
                agent.SetDestination(waypointsList[Random.Range(0, waypointsList.Count)].position);
            }
        }       
    }
}
