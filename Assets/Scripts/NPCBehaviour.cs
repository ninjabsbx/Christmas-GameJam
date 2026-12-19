using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

public class NPCBehaviour : MonoBehaviour
{
    public float radius;
    [Range(0,360)]
    public float angle;


    public GameObject playerRef;

    public LayerMask TargetMask;
    public LayerMask Obstructionmask;

    public bool canSeePlayer;


    private void Start()
    {
        playerRef = GameObject.FindGameObjectWithTag("Player");
        StartCoroutine(FOVRoutine());
    }
    private IEnumerator FOVRoutine()
    {
        float delay = 0.2f;
        WaitForSeconds wait = new WaitForSeconds(delay);

        while (true)
        {
            yield return wait;
            FieldOfViewCheck();
        }
    }
    private void FieldOfViewCheck()
    {
        Collider[] rangechecks = Physics.OverlapSphere(transform.position, radius, TargetMask);

        if (rangechecks.Length != 0 )
        {
            Transform target = rangechecks[0].transform;
            Vector3 directiontotarget = (target.position - transform.position).normalized;

            if (Vector3.Angle(transform.position,directiontotarget) < angle /2 )
            {
                float distancetotarget = Vector3.Distance(transform.position, target.position);

                if (Physics.Raycast(transform.position, directiontotarget, Obstructionmask))
                    canSeePlayer = true;
                else 
                    canSeePlayer = false;
            }
            else
            {
                canSeePlayer = false;
            }
        }
        else if (canSeePlayer)
        {
            canSeePlayer = false;
        }
    }
}
