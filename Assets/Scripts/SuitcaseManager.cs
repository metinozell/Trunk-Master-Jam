using UnityEngine;
using System.Collections;
using UnityEngine.UI; 
public class SuitcaseManager : MonoBehaviour
{
    [Header("Movement")]
    private Vector3 targetPosition;
    public bool isMoving = false;
    [SerializeField] private float moveSpeed = 7f;
    [SerializeField] private float scaleSpeed = 7f;
    [SerializeField] private float rotationSpeed = 7f;
    
    [Header("Suitcase Properties")]
    public string suitcaseColor;
    public bool isBlocked = false;
    
    [Header("Visual")]
    private SpriteRenderer spriteRenderer;
    private Color originalColor;
    private Vector3 originalScale;
    private Vector3 targetScale;
    
    [Header("Sounds")]
    private AudioManager audioManager;
    
    [Header("References")]
    private InGameManager inGameManager; 
    void Start()
    {
        InitializeComponents();
                StartCoroutine(CheckBlockRoutine()); 
    }
    
    void InitializeComponents()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer != null)
        {
            originalColor = spriteRenderer.color;
        }
        
        inGameManager = FindObjectOfType<InGameManager>();
        audioManager = FindObjectOfType<AudioManager>();
        
        originalScale = transform.localScale;
        targetScale = originalScale;
        
        if (inGameManager == null)
        {
            Debug.LogWarning("InGameManager bulunamadı! SuitcaseManager düzgün çalışmayabilir.");
        }
    }
    
    void Update()
    {
        HandleMovement();
    }
    
        void HandleMovement()
    {
        if (isMoving)
        {
                        transform.position = Vector3.Lerp(
                transform.position, 
                targetPosition, 
                moveSpeed * Time.deltaTime
            );
            
                        transform.localScale = Vector3.Lerp(
                transform.localScale, 
                targetScale, 
                scaleSpeed * Time.deltaTime
            );
            
                        transform.rotation = Quaternion.Lerp(
                transform.rotation, 
                Quaternion.identity, 
                rotationSpeed * Time.deltaTime
            );
            
                        if (Vector3.Distance(transform.position, targetPosition) < 0.05f)
            {
                OnReachedTarget();
            }
        }
    }
    
    void OnReachedTarget()
    {
                isMoving = false;
        transform.position = targetPosition;
        transform.localScale = targetScale;
        transform.rotation = Quaternion.identity;
        
                if (inGameManager != null)
        {
            inGameManager.CheckAndDestroyMatches(suitcaseColor);
        }
    }
    
        
    public void MoveTo(Vector3 newPosition)
    {
        targetPosition = newPosition;
        isMoving = true;
        targetScale = new Vector3(1.2f, 2.7f, 1f); 
        
        if (audioManager != null)
        {
            audioManager.PlayClip(audioManager.slideSound);
        }
    }
    
        
    public void StartDestructionSequence() 
    {
        if (isMoving) return;         
        if (audioManager != null)
        {
            audioManager.PlayClip(audioManager.matchSound);
        }
        
                StartCoroutine(DestroyAnimation());
    }

        System.Collections.IEnumerator CheckBlockRoutine()
    {
        WaitForSeconds wait = new WaitForSeconds(0.2f); 
        
        while (true)
        {
            if (!isMoving) 
            {
                CheckBlockedStatus();
            }
            yield return wait;
        }
    }

    void CheckBlockedStatus()
    {
        if (spriteRenderer == null) return;
        
        Vector2 boxSize = new Vector2(transform.localScale.x * 0.8f, transform.localScale.y * 0.8f);
        Collider2D[] hits = Physics2D.OverlapBoxAll(transform.position, boxSize, 0);
        bool amIBlocked = false;
        
        foreach (Collider2D hit in hits)
        {
            if (hit.gameObject != gameObject && hit.CompareTag("Suitcase"))
            {
                SpriteRenderer otherRenderer = hit.GetComponent<SpriteRenderer>();
                if (otherRenderer != null && otherRenderer.sortingOrder > spriteRenderer.sortingOrder)
                {
                    amIBlocked = true;
                    break;
                }
            }
        }

        isBlocked = amIBlocked;
        spriteRenderer.color = isBlocked ? Color.gray : originalColor;
    }
    
        System.Collections.IEnumerator DestroyAnimation()
    {
        float elapsed = 0f;
        float duration = 0.3f;
        Vector3 startScale = transform.localScale;
        
                while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            float t = elapsed / duration;
            transform.localScale = Vector3.Lerp(startScale, Vector3.zero, t);
            
            if (spriteRenderer != null)
            {
                Color color = spriteRenderer.color;
                color.a = Mathf.Lerp(1, 0, t);
                spriteRenderer.color = color;
            }
            
            yield return null;
        }

                Destroy(gameObject); 
        
                if(inGameManager != null)
        {
            inGameManager.CheckWinCondition(); 
        }
    }
    
        public string GetColor() => suitcaseColor;
    public bool IsBlocked() => isBlocked;
    public bool IsMoving() => isMoving;
}