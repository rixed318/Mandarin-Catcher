using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
[RequireComponent(typeof(CircleCollider2D))]
public class scrMandarin : MonoBehaviour
{
    [Header("Activation")]
    [SerializeField] private int minStageToSpawn = 1;
    [SerializeField] private float firstStartDelay = 0f;
    [SerializeField] private float nextCycleDelayMin = 0.35f;
    [SerializeField] private float nextCycleDelayMax = 0.85f;

    [Header("Spawn Area")]
    [SerializeField] private float minX = -5.2f;
    [SerializeField] private float maxX = 5.2f;
    [SerializeField] private float spawnY = 4.5f;
    [SerializeField] private float shadowY = -2.45f;

    [Header("Balance")]
    [SerializeField] private Transform player;
    [SerializeField] private float reactionReserve = 0.35f;
    [SerializeField] private float reachSafetyMultiplier = 0.78f;
    [SerializeField] private float catchHeightOffset = 0.7f;

    [Header("Warning")]
    [SerializeField] private SpriteRenderer warningShadow;

    [Header("Fallback Materials")]
    [SerializeField] private Material normalMaterial;
    [SerializeField] private Material goldMaterial;
    [SerializeField] private Material rottenMaterial;

    [Header("2D Sprites")]
    [SerializeField] private Sprite normalSprite;
    [SerializeField] private Sprite goldSprite;
    [SerializeField] private Sprite rottenSprite;
    [SerializeField] private float fallRotationSpeed = 95f;

    private Rigidbody2D _rb;
    private CircleCollider2D _collider;
    private MeshRenderer _meshRenderer;
    private SpriteRenderer _spriteRenderer;

    private MandarinType currentType;
    private float targetX;
    private float spinDirection = 1f;
    private bool isFalling;

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _collider = GetComponent<CircleCollider2D>();
        _meshRenderer = GetComponent<MeshRenderer>();
        _spriteRenderer = GetComponent<SpriteRenderer>();

        if (player == null)
        {
            GameObject playerObject = GameObject.FindGameObjectWithTag("Player");

            if (playerObject != null)
                player = playerObject.transform;
        }
    }

    private void Start()
    {
        StartCoroutine(MandarinLoop());
    }

    private IEnumerator MandarinLoop()
    {
        HideMandarin();

        yield return new WaitForSeconds(firstStartDelay);

        while (true)
        {
            if (GameManager2D.Instance != null && GameManager2D.Instance.IsGameOver)
            {
                HideMandarin();
                yield return null;
                continue;
            }

            if (GameManager2D.Instance != null && GameManager2D.Instance.Level < minStageToSpawn)
            {
                HideMandarin();
                yield return new WaitForSeconds(0.5f);
                continue;
            }

            StartWarning();

            float warningDuration = GetWarningDuration();
            float timer = 0f;

            while (timer < warningDuration)
            {
                if (GameManager2D.Instance != null && GameManager2D.Instance.IsGameOver)
                {
                    HideMandarin();
                    yield break;
                }

                timer += Time.deltaTime;
                UpdateWarningShadow(timer / warningDuration);

                yield return null;
            }

            StartFalling();

            while (isFalling)
                yield return null;

            HideMandarin();

            float delay = Random.Range(nextCycleDelayMin, nextCycleDelayMax);
            yield return new WaitForSeconds(delay);
        }
    }

    private void FixedUpdate()
    {
        if (!isFalling)
            return;

        if (GameManager2D.Instance != null && (GameManager2D.Instance.IsGameOver || GameManager2D.Instance.IsPaused))
            return;

        float speed = 3f;
        float wind = 0f;

        if (GameManager2D.Instance != null)
        {
            speed = GameManager2D.Instance.MandarinSpeed;
            wind = GameManager2D.Instance.WindStrength;
        }

        float windOffset = 0f;
        if (wind > 0.01f)
            windOffset = Mathf.Sin(Time.time * 2.4f + targetX) * wind * Time.fixedDeltaTime;

        Vector2 nextPosition = _rb.position + new Vector2(windOffset, -speed * Time.fixedDeltaTime);
        nextPosition.x = Mathf.Clamp(nextPosition.x, minX, maxX);
        _rb.MovePosition(nextPosition);

        float rotSpeed = currentType == MandarinType.Gold ? fallRotationSpeed * 1.4f : fallRotationSpeed;
        transform.Rotate(0f, 0f, spinDirection * rotSpeed * Time.fixedDeltaTime);

        if (warningShadow != null && warningShadow.gameObject.activeSelf)
        {
            Vector3 sp = warningShadow.transform.position;
            sp.x = nextPosition.x;
            warningShadow.transform.position = sp;
        }
    }

    private void StartWarning()
    {
        isFalling = false;

        targetX = ChooseBalancedX();
        currentType = ChooseMandarinType();

        transform.position = new Vector3(targetX, spawnY, transform.position.z);

        _rb.linearVelocity = Vector2.zero;
        _rb.angularVelocity = 0f;

        if (_collider != null)
            _collider.enabled = false;

        if (_meshRenderer != null)
            _meshRenderer.enabled = false;

        if (_spriteRenderer != null)
            _spriteRenderer.enabled = false;

        transform.rotation = Quaternion.identity;

        if (warningShadow != null)
        {
            warningShadow.gameObject.SetActive(true);
            warningShadow.transform.position = new Vector3(targetX, shadowY, warningShadow.transform.position.z);
            warningShadow.transform.localScale = new Vector3(1f, 0.2f, 1f);
            SetShadowAlpha(0.18f);
        }
    }

    private void StartFalling()
    {
        isFalling = true;
        spinDirection = Random.value > 0.5f ? 1f : -1f;

        transform.position = new Vector3(targetX, spawnY, transform.position.z);
        transform.rotation = Quaternion.identity;

        bool usingSprite = ApplyVisuals();

        if (_collider != null)
            _collider.enabled = true;

        if (_spriteRenderer != null)
            _spriteRenderer.enabled = usingSprite;

        if (_meshRenderer != null)
            _meshRenderer.enabled = !usingSprite;

        if (warningShadow != null)
            warningShadow.gameObject.SetActive(false);
    }

    private float ChooseBalancedX()
    {
        if (player == null || GameManager2D.Instance == null)
            return Random.Range(minX, maxX);

        float playerSpeed = GameManager2D.Instance.PlayerSpeed;
        float mandarinSpeed = GameManager2D.Instance.MandarinSpeed;
        float warningDuration = GameManager2D.Instance.WarningDuration;

        float catchY = player.position.y + catchHeightOffset;
        float fallTime = Mathf.Max(0.1f, (spawnY - catchY) / mandarinSpeed);

        float availableTime = warningDuration + fallTime - reactionReserve;
        float reachableDistance = playerSpeed * availableTime * reachSafetyMultiplier;

        reachableDistance = Mathf.Clamp(reachableDistance, 1.8f, maxX - minX);

        float left = Mathf.Max(minX, player.position.x - reachableDistance);
        float right = Mathf.Min(maxX, player.position.x + reachableDistance);

        return Random.Range(left, right);
    }

    private MandarinType ChooseMandarinType()
    {
        int stage = 1;
        float goldBonus = 0f;
        float rottenBonus = 0f;

        if (GameManager2D.Instance != null)
        {
            stage = GameManager2D.Instance.Level;
            if (GameManager2D.Instance.CurrentLevelData != null)
            {
                goldBonus = GameManager2D.Instance.CurrentLevelData.goldChanceBonus;
                rottenBonus = GameManager2D.Instance.CurrentLevelData.rottenChanceBonus;
            }
        }

        float goldChance = 0f;
        float rottenChance = 0f;

        if (stage >= 3)
            goldChance = Mathf.Min(0.12f + (stage - 3) * 0.02f + goldBonus, 0.35f);

        if (stage >= 4)
            rottenChance = Mathf.Min(0.08f + (stage - 4) * 0.02f + rottenBonus, 0.30f);

        float roll = Random.value;

        if (roll < rottenChance)
            return MandarinType.Rotten;

        if (roll < rottenChance + goldChance)
            return MandarinType.Gold;

        return MandarinType.Normal;
    }

    private bool ApplyVisuals()
    {
        LevelData data = GameManager2D.Instance != null ? GameManager2D.Instance.CurrentLevelData : null;

        Sprite targetSprite = null;
        if (currentType == MandarinType.Normal)
            targetSprite = data != null && data.normalSprite != null ? data.normalSprite : normalSprite;
        else if (currentType == MandarinType.Gold)
            targetSprite = data != null && data.goldSprite != null ? data.goldSprite : goldSprite;
        else if (currentType == MandarinType.Rotten)
            targetSprite = data != null && data.rottenSprite != null ? data.rottenSprite : rottenSprite;

        if (_spriteRenderer != null && targetSprite != null)
        {
            _spriteRenderer.sprite = targetSprite;
            _spriteRenderer.color = Color.white;
            return true;
        }

        if (_meshRenderer == null)
            return false;

        Material targetMaterial = null;

        if (currentType == MandarinType.Normal)
            targetMaterial = data != null && data.normalMaterial != null ? data.normalMaterial : normalMaterial;

        if (currentType == MandarinType.Gold)
            targetMaterial = data != null && data.goldMaterial != null ? data.goldMaterial : goldMaterial;

        if (currentType == MandarinType.Rotten)
            targetMaterial = data != null && data.rottenMaterial != null ? data.rottenMaterial : rottenMaterial;

        if (targetMaterial != null)
            _meshRenderer.material = targetMaterial;

        return false;
    }

    private void HideMandarin()
    {
        isFalling = false;

        if (_collider != null)
            _collider.enabled = false;

        if (_meshRenderer != null)
            _meshRenderer.enabled = false;

        if (_spriteRenderer != null)
            _spriteRenderer.enabled = false;

        transform.rotation = Quaternion.identity;

        if (warningShadow != null)
            warningShadow.gameObject.SetActive(false);
    }

    private float GetWarningDuration()
    {
        if (GameManager2D.Instance != null)
            return GameManager2D.Instance.WarningDuration;

        return 3f;
    }

    private void UpdateWarningShadow(float progress)
    {
        if (warningShadow == null)
            return;

        if (progress < 0.33f)
        {
            SetShadowAlpha(0.18f);
            warningShadow.transform.localScale = new Vector3(1.0f, 0.20f, 1f);
        }
        else if (progress < 0.66f)
        {
            SetShadowAlpha(0.36f);
            warningShadow.transform.localScale = new Vector3(1.15f, 0.25f, 1f);
        }
        else
        {
            SetShadowAlpha(0.60f);
            warningShadow.transform.localScale = new Vector3(1.3f, 0.30f, 1f);
        }
    }

    private void SetShadowAlpha(float alpha)
    {
        if (warningShadow == null)
            return;

        Color color = warningShadow.color;
        color.r = 0f;
        color.g = 0f;
        color.b = 0f;
        color.a = alpha;

        warningShadow.color = color;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!isFalling)
            return;

        if (other.CompareTag("Player"))
        {
            if (GameManager2D.Instance != null)
                GameManager2D.Instance.MandarinCaught(currentType, transform.position);

            isFalling = false;
        }

        if (other.CompareTag("Finish"))
        {
            if (GameManager2D.Instance != null)
                GameManager2D.Instance.MandarinMissed(currentType, transform.position);

            isFalling = false;
        }
    }
}