using UnityEngine;
using UnityEngine.AI; 

public class NPCFollow : MonoBehaviour
{
    private Transform playerTransform;
    private NavMeshAgent agent;
    private Animator animator;

    [Header("Jarak Deteksi")]
    public float deteksiJarak = 15f; 

    [Header("Fitur Roaming (Timer System)")]
    public float radiusRoaming = 25f; 
    public float durasiRoamingAcak = 5f; 
    
    private float timerRoaming;

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        animator = GetComponent<Animator>();

        PlayerManager player = Object.FindAnyObjectByType<PlayerManager>();
        
        if (player != null)
        {
            playerTransform = player.transform;
        }
        else
        {
            Debug.LogError("NPC Error: PlayerManager tidak ditemukan!");
        }

        SetTitikRoamingBaru();
        timerRoaming = durasiRoamingAcak;
    }

    void Update()
    {
        if (playerTransform == null || agent == null || animator == null) return;

        float jarakKePlayer = Vector3.Distance(transform.position, playerTransform.position);

        if (jarakKePlayer <= deteksiJarak)
        {
            agent.SetDestination(playerTransform.position);
            AturAnimasiPergerakan();
            
            timerRoaming = durasiRoamingAcak; 
        }
        else
        {
            timerRoaming -= Time.deltaTime;

            if (timerRoaming <= 0)
            {
                SetTitikRoamingBaru();
                timerRoaming = durasiRoamingAcak; 
            }

            AturAnimasiPergerakan();
        }
    }

    void AturAnimasiPergerakan()
    {
        if (agent.velocity.magnitude > 0.1f)
        {
            animator.Play("metarig|Walk");
        }
        else
        {
            animator.Play("metarig|Idle");
        }
    }

    void SetTitikRoamingBaru()
    {
        Vector3 arahAcak = Random.insideUnitSphere * radiusRoaming;
        arahAcak += transform.position;

        NavMeshHit hit;
        if (NavMesh.SamplePosition(arahAcak, out hit, radiusRoaming, NavMesh.AllAreas))
        {
            agent.SetDestination(hit.position);
        }
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, deteksiJarak);

        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, radiusRoaming);
    }
}