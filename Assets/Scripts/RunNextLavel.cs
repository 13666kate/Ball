using UnityEngine;
using WildBall.Inputs;
using WildBall.SceneRun;


public class RunNextLavel : IndexScene
    {
   
       [SerializeField]  private  int nextIndexDceneLavel;
       [SerializeField] private int resetIndexLavel;
       [SerializeField] private GameObject CanvasGameOver;
       [SerializeField] private MonoBehaviour playerController;


    private void OnTriggerEnter(Collider other)
        {

        switch (other.tag)
        {
            case GlobalStringVars.TAG_FINISH_NEXT:
                GoToLavel(nextIndexDceneLavel);
                break;
            case GlobalStringVars.TAG_GAMEOVER:
                CanvasGameOver.SetActive(true);
                playerController.enabled = false;
                break;

            case GlobalStringVars.TAG_FINISH_RESTART:
                GoToLavel(resetIndexLavel);
                break;

        }
       }
    }
