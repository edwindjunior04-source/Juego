using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    private Animator animator;
    public GameObject attackHitbox;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        attackHitbox.SetActive(false); 
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            animator.SetTrigger("isAttacking");
        }
    }

    
    public void EnableHitbox()
    {
        attackHitbox.SetActive(true);
    }

    
    public void DisableHitbox()
    {
        attackHitbox.SetActive(false);
    }
}
