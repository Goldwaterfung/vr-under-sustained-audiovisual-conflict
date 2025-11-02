using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

/// <summary>
/// Use physics raycast hit from mouse click to set agent destination 
/// </summary>
[RequireComponent(typeof(NavMeshAgent))]
    public class NavLoop : MonoBehaviour
{
    NavMeshAgent m_Agent;
    public List<Transform> goals = new List<Transform>();
    private int m_NextGoal = 0;

    void Start()
    {
        m_Agent = GetComponent<NavMeshAgent>();
    }

    void Update()
    {
        float distance = Vector3.Distance(m_Agent.transform.position, goals[m_NextGoal].position);
        if (distance < 0.5f)
        {
            if (m_NextGoal >= goals.Count - 1)
            {
                m_NextGoal = 0;
            }
            else
            {
                m_NextGoal = m_NextGoal + 1;
            }
            //m_NextGoal = m_NextGoal != 2 ? m_NextGoal + 1 : 0;
        }
        m_Agent.destination = goals[m_NextGoal].position;
    }
    }
