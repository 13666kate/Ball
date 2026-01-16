using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;
namespace WildBall.Inputs
{
    [RequireComponent(typeof(Rigidbody))]


    public class AnimationScript : MonoBehaviour
    {

        private Rigidbody rb;
        private GameObject componentDeliteCubeStone , triggerNameDeliteStoneObject ;
        [SerializeField] Animator animator;
        [SerializeField] private string TriggerNameAnimator;
       

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
            componentDeliteCubeStone = GameObject.Find(GlobalStringVars.STONE_Delite);
            triggerNameDeliteStoneObject = GameObject.Find(GlobalStringVars.SPHERE_DELETE_STONE_NAME);
          //  updownStoneInvertAnimation = GameObject.Find(GlobalStringVars.ANIMATION_INVERT_STONE_UPDOWN);
           
        }


       
        private void OnTriggerEnter(Collider other)
        {
             AnimatorControllerParameter parametrType = null;
            if (other.CompareTag(GlobalStringVars.TAG_BALL))
            {
               
                StartCoroutine(BallActiveFalse());
                BoolTypeRunAnimator();

                if (parametrType != null && parametrType.type == AnimatorControllerParameterType.Trigger)
                {
                    animator.SetTrigger(TriggerNameAnimator);
                }
            }
        }

        private void BoolTypeRunAnimator()
        {

            if (animator == null) return;
            animator.SetBool(TriggerNameAnimator, true);
            
        }
                
        

        private IEnumerator BallActiveFalse()
        {
          if (componentDeliteCubeStone != null && this.gameObject == triggerNameDeliteStoneObject)
            {

                componentDeliteCubeStone.SetActive(false);
                yield return new WaitForSeconds(3f);
                componentDeliteCubeStone.SetActive(true);
            }

        }
    }
}
