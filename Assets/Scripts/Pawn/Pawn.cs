using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.AI;
using Cumeo.Utils;
using Unity.VisualScripting;
using System.Data.Common;
using UnityEngine.Animations.Rigging;

public class Pawn : MonoBehaviour, IDamageable
{
    public Guid id;
    public NavMeshPath path;

    public StatesEnum state;

    [Header("BaseData")]
    public PawnInfo pawnInfo;
    public WeaponInfo weaponInfo;
    
    [Header("Navigation")]
    [ReadOnly] public float previewMovePointsSpent;
    [ReadOnly] public float previewMovePointsRemaining;
    [HideInInspector] public List<Vector3> pathCorners;
    [HideInInspector] public Vector3 finalPathPoint;

    [Header("Stats")]
    public int MaxHealth;
    public int CurrentHealth;
    public int armorClass;

    public float MaxMovePoints;
    public float CurrentMovePoints;

    public int maxActionPoints;
    public int actionPoints;

    public int initiative;

    [Header("Aim (debug slider: change it in Play mode)")]
    [Range(0f, 100f)] public float aimSkill = 50f;

    [Header("Components")]
    public EnemyAI AI;

    [Header("If you see this, something is wrong")]
    GameEvents gameEvents;
    SphereCollider DetectionRadius;
    [HideInInspector] public NavMeshAgent navMeshAgent;
    NavMeshObstacle navMeshObstacle;
    EventCameraAssigner eventCameraAssigner;
    AnimatorController animatorController;
    public RigBuilder rigBuilder;
    [HideInInspector] public GameObject selectedUnitSelectionSign;
    [HideInInspector] public WorldSpaceUIBar HealthBar;
    BodyPart[] bodyParts;
    WeaponSocket weaponSocket;
    RangedWeapon EquipedWeapon;

    int IDamageable.CurrentHealth { get => CurrentHealth; set => CurrentHealth = value; }
    int IDamageable.MaxHealth { get => MaxHealth; set => MaxHealth = value; }

    public void Initialize()
    {    
        id = Guid.NewGuid();

        gameEvents = GameManager.gameEvents;

        selectedUnitSelectionSign = transform.GetChild(0).Find("SelectionSign").gameObject;
        selectedUnitSelectionSign.SetActive(false);

        gameEvents.onPawnsTurn += BeginTurn;
        gameEvents.onShootingModeActivated += StartAimming;
        gameEvents.onShootingModeDeactivated += StopAimming;

        // Getting Components
        navMeshAgent = GetComponent<NavMeshAgent>();
        navMeshObstacle = GetComponent<NavMeshObstacle>();
        animatorController = GetComponentInChildren<AnimatorController>();
        rigBuilder = GetComponentInChildren<RigBuilder>();
        eventCameraAssigner = GetComponentInChildren<EventCameraAssigner>();
        HealthBar = GetComponentInChildren<WorldSpaceUIBar>();
        bodyParts = GetComponentsInChildren<BodyPart>();
        weaponSocket = GetComponentInChildren<WeaponSocket>();
        weaponSocket.Initialize(weaponInfo, this);

        EquipedWeapon = GetComponentInChildren<RangedWeapon>();

        // Initializations
        animatorController.Initialize(navMeshAgent);
        eventCameraAssigner.Initialize();
        HealthBar.Initialize(pawnInfo.baseMaxHealth, pawnInfo.baseCurrentHealth);

        foreach (var bodyPart in bodyParts)
        {
            bodyPart.Initialize(this);
        }

        EquipedWeapon.Initialize(weaponInfo, this);
        
        // Geting Info
        path = new NavMeshPath();

        state = StatesEnum.Inactive;

        MaxHealth = pawnInfo.baseMaxHealth;
        CurrentHealth = pawnInfo.baseCurrentHealth;
        MaxMovePoints = pawnInfo.baseMovePoints;
        CurrentMovePoints = MaxMovePoints;
        maxActionPoints = pawnInfo.baseActionPoints;
        actionPoints = maxActionPoints;
        aimSkill = pawnInfo.baseAimSkill;
        initiative = getInitiative();

        navMeshAgent.enabled = false;
        navMeshObstacle.enabled = true;

        if (gameObject.TryGetComponent<EnemyAI>(out EnemyAI enemyAI))
        {
            DetectionRadius = GetComponentInChildren<SphereCollider>();
            AI = enemyAI;
            enemyAI.Initialize(pawnInfo, weaponInfo, this);
        } 
    }

    public int getInitiative()
    {
        return UnityEngine.Random.Range(1, 21);
    }

    private IEnumerator enableNavMeshAgent()
    {
        navMeshObstacle.enabled = false;
        yield return null;
        if (this == null || gameObject == null) yield break;
        navMeshAgent.enabled = true;
    }

    public void BeginTurn(Guid givenID)
    {
        if (givenID != id) return;

        StartCoroutine(enableNavMeshAgent());

        state = StatesEnum.Active;
        CurrentMovePoints = MaxMovePoints;
        previewMovePointsRemaining = CurrentMovePoints;
        previewMovePointsSpent = 0f;
        actionPoints = maxActionPoints;

        if (AI != null)
        {
            print("AI turn begin");
            StartCoroutine(BeginAITurn());
        }
    }

    private IEnumerator BeginAITurn()
    {
        yield return enableNavMeshAgent();
        AI.BeginTurn();
    }

    private float GetPathDistance(List<Vector3> pathToMeasure)
    {
        float distance = 0f;

        for (int i = 0; i < pathToMeasure.Count - 1; i++)
        {
            distance += Vector3.Distance(pathToMeasure[i], pathToMeasure[i + 1]);
        }

        return distance;
    }

    public IEnumerator MoveAlongPath()
    {
        if (path == null)
        {
            yield break;
        }

        float distanceTraveled = GetPathDistance(pathCorners);

        state = StatesEnum.Busy;

        navMeshAgent.SetPath(path);

        while ((transform.position - finalPathPoint).magnitude > 0.1f)
        {
            if (navMeshAgent.hasPath)
            {
                pathCorners = new List<Vector3>(navMeshAgent.path.corners);
            }

            yield return null;
        }

        navMeshAgent.ResetPath();
        CurrentMovePoints = Mathf.Max(0f, CurrentMovePoints - distanceTraveled);
        previewMovePointsRemaining = CurrentMovePoints;
        previewMovePointsSpent = 0f;

        state = StatesEnum.Active;
        gameEvents.HidePath(id);

        yield break;
    }

    public RangedWeapon Weapon => EquipedWeapon;

    public bool CanSpendActionPoints(int cost)
    {
        return actionPoints >= cost;
    }

    public bool TrySpendActionPoints(int cost)
    {
        if (actionPoints < cost)
        {
            print($"{pawnInfo.name} can't act, not enough action points");
            return false;
        }

        actionPoints -= cost;
        return true;
    }

    public void StartAimming()
    {
        animatorController.AnimationTriggerDelegate("StartAiming");
    }
        public void StopAimming()
    {
        animatorController.AnimationTriggerDelegate("StopAiming");
    }

    public void TakeDamage(int damageFromBodyPart)
    {
        print($"{gameObject.name} took {damageFromBodyPart} damage from body part.");
        
        if (CurrentHealth - damageFromBodyPart <= 0)
        {
            print($"{gameObject.name} has died.");

            CurrentHealth = 0;
            HealthBar.ChangeValue(-damageFromBodyPart);
            gameEvents.Die(id);
            gameObject.SetActive(false);
        }
        else
        {
            CurrentHealth -= damageFromBodyPart;
            HealthBar.ChangeValue(-damageFromBodyPart);
        }
    }

    public Guid guid { get => id; }

    public IEnumerator EndTurn()
    {
        print("AI turn end");
        if (!navMeshAgent.enabled || !navMeshAgent.isOnNavMesh)
        {
            yield break;
        }
        navMeshAgent.ResetPath();

        navMeshAgent.enabled = false;
        yield return null;
        navMeshObstacle.enabled = true;
        state = StatesEnum.Inactive;
    }
}