using System.Collections; // محتاجين دي عشان الـ IEnumerator
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Base class for enemies
/// </summary>
public class Enemy : MonoBehaviour
{
    // --- التعديل الجديد هنا ---
    protected bool canAct = false; // متغير بيتحكم هل العدو يقدر يتحرك ويضرب ولا لسه
    [Tooltip("Time in seconds to wait after spawning before acting")]
    public float spawnDelay = 1.0f;
    // -----------------------

    private const string Level2SceneName = "Level2";

    [Header("Movement Settings")]
    public float moveSpeed = 2.0f;
    public bool canMove = true;
    protected Rigidbody enemyRigidbody = null;

    [Header("Behavior Settings")]
    public Transform target = null;
    public EnemyAttacker attacker = null;
    public float maximumMoveRange = 5.0f;
    public float maximumAttackRange = 5.0f;
    public bool doesAttack = false;
    public bool moveWhileAttacking = false;

    [Header("Line of Sight Settings")]
    public bool lineOfSightToMove = true;
    public bool lineOfSightToAttack = true;
    public LayerMask lineOfSightHitLayers;

    public enum ActionState { Idle, Moving, Attacking }
    public ActionState actionState = ActionState.Idle;

    [Header("Effects")]
    public GameObject attackEffect;

    protected bool isIdle = false;
    protected bool isAttacking = false;
    protected bool isMoving = false;

    [Header("Level Difficulty Scaling")]
    public float level2MoveSpeedMultiplier = 1.2f;
    public float level2AttackRangeMultiplier = 1.15f;
    public float level2MoveRangeMultiplier = 1.15f;

    private void Start()
    {
        Setup();
        // --- تشغيل الانتظار أول ما يظهر ---
        StartCoroutine(WaitAfterSpawn());
    }

    // Coroutine لتعطيل العدو لمدة ثانيتين
    IEnumerator WaitAfterSpawn()
    {
        canAct = false;
        yield return new WaitForSeconds(spawnDelay);
        canAct = true;
    }

    private void FixedUpdate()
    {
        // لو لسه مخلصش الثواني، هيفضل Idle ومش هيعمل حاجة
        if (!canAct)
        {
            isIdle = true;
            isMoving = false;
            isAttacking = false;
            HandleAnimation();
            return;
        }

        HandleMovement();
        HandleActions();
        HandleAnimation();
    }

    protected virtual void Setup()
    {
        enemyRigidbody = GetComponent<Rigidbody>();
        if (attacker == null)
        {
            attacker = GetComponent<EnemyAttacker>();
        }
        if (target == null && GameObject.FindGameObjectWithTag("Player") != null)
        {
            target = GameObject.FindGameObjectWithTag("Player").transform;
        }

        ApplySceneDifficultyTuning();
        SetUpAnimator();
    }

    private void ApplySceneDifficultyTuning()
    {
        if (SceneManager.GetActiveScene().name != Level2SceneName)
        {
            return;
        }

        moveSpeed *= level2MoveSpeedMultiplier;
        maximumAttackRange *= level2AttackRangeMultiplier;
        maximumMoveRange *= level2MoveRangeMultiplier;
    }

    protected virtual void HandleMovement()
    {
        // تم إضافة شرط !canAct لزيادة الأمان
        if (!canAct) return;

        bool attackMove = moveWhileAttacking == true || isAttacking == false;
        bool hasLineOfSight = true;

        if (lineOfSightToMove)
        {
            hasLineOfSight = HasLineOfSight();
        }

        if (canMove && enemyRigidbody != null && attackMove && hasLineOfSight && target != null && (target.position - transform.position).magnitude < maximumMoveRange)
        {
            Vector3 desiredMovement = CalculateDesiredMovement();
            Quaternion desiredRotation = CalculateDesiredRotation();

            enemyRigidbody.linearVelocity = Vector3.zero;
            enemyRigidbody.angularVelocity = Vector3.zero;

            enemyRigidbody.MovePosition(desiredMovement);
            enemyRigidbody.MoveRotation(desiredRotation);

            isMoving = true;
        }
        else if (isAttacking)
        {
            isMoving = false;
            isIdle = false;
        }
        else
        {
            if (enemyRigidbody != null)
            {
                enemyRigidbody.linearVelocity = Vector3.zero;
                enemyRigidbody.angularVelocity = Vector3.zero;
            }

            isMoving = false;
            isIdle = true;
        }
    }

    protected virtual void HandleActions()
    {
        if (canAct) // لا يهاجم إلا لو مسموح له
        {
            TryToAttack();
        }
    }

    protected virtual void TryToAttack()
    {
        if (doesAttack && attacker != null && target != null && (target.position - transform.position).magnitude < maximumAttackRange)
        {
            if (!lineOfSightToAttack || (lineOfSightToAttack && HasLineOfSight()))
            {
                isAttacking = attacker.Attack();
                if (isAttacking && attackEffect != null)
                {
                    Instantiate(attackEffect, transform.position, Quaternion.identity, null);
                }
            }
            else
            {
                isAttacking = false;
            }
        }
        else
        {
            isAttacking = false;
        }
    }

    protected virtual Vector3 CalculateDesiredMovement() { return transform.position; }
    protected virtual Quaternion CalculateDesiredRotation() { return transform.rotation; }

    [Header("Animation")]
    public Animator animator;
    public string idleBooleanName;
    public string moveBooleanName;
    public string attackBooleanName;

    bool hasIdleBoolean = false;
    bool hasAttackBoolean = false;
    bool hasMovingBoolean = false;

    protected void HandleAnimation()
    {
        if (isAttacking) SetState(ActionState.Attacking);
        else if (isMoving) SetState(ActionState.Moving);
        else if (isIdle) SetState(ActionState.Idle);
    }

    protected void SetState(ActionState action)
    {
        actionState = action;
        if (animator != null)
        {
            if (hasIdleBoolean) animator.SetBool(idleBooleanName, actionState == ActionState.Idle);
            if (hasMovingBoolean) animator.SetBool(moveBooleanName, actionState == ActionState.Moving);
            if (hasAttackBoolean) animator.SetBool(attackBooleanName, actionState == ActionState.Attacking);
        }
    }

    void SetUpAnimator()
    {
        if (animator != null)
        {
            if (ContainsParam(animator, idleBooleanName, AnimatorControllerParameterType.Bool)) hasIdleBoolean = true;
            if (ContainsParam(animator, moveBooleanName, AnimatorControllerParameterType.Bool)) hasMovingBoolean = true;
            if (ContainsParam(animator, attackBooleanName, AnimatorControllerParameterType.Bool)) hasAttackBoolean = true;
        }
    }

    bool ContainsParam(Animator animator, string parameterName, AnimatorControllerParameterType type)
    {
        foreach (AnimatorControllerParameter parameter in animator.parameters)
        {
            if (parameter.name == parameterName && type == parameter.type) return true;
        }
        return false;
    }

    protected virtual bool HasLineOfSight()
    {
        if (target != null)
        {
            RaycastHit hit = new RaycastHit();
            Ray ray = new Ray(transform.position, target.position - transform.position);
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, lineOfSightHitLayers))
            {
                if (hit.transform == target || target.IsChildOf(hit.transform)) return true;
            }
        }
        return false;
    }

    private void OnValidate()
    {
        moveSpeed = Mathf.Max(0f, moveSpeed);
        maximumMoveRange = Mathf.Max(0f, maximumMoveRange);
        maximumAttackRange = Mathf.Max(0f, maximumAttackRange);
    }
}