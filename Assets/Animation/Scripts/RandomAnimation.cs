using UnityEngine;

public class RandomAnimation : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Animator animator;
    private string[] namesTriggersAnimation = { "AnimationOne", "AnimationTwo", "AnimationThree" };
    void Awake()
    {
        animator = GetComponent<Animator>();
    }


   public void RandomAnmation()
    {
        if (animator == null) return;

        int rand = Random.Range(0, namesTriggersAnimation.Length);
        animator.SetTrigger(namesTriggersAnimation[rand]);
    }

}
