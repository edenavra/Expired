using UnityEngine;

public class OveshDropAnimation : MonoBehaviour
{
    private static readonly int State = Animator.StringToHash("State");
    private Animator animator;

    void OnEnable()
    {
        animator = GetComponent<Animator>();
        int randomState = Random.Range(0, 3); // Random.Range with max exclusive
        animator.SetInteger(State, randomState);
    }

}
