using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class RaceCheckpoint : MonoBehaviour
{
    [SerializeField] private RaceManager raceManager;

    [Header("Checkpoint Settings")]
    [SerializeField] private bool isFinishLine = false;

    [SerializeField] private int checkpointIndex = 0;

    private void Reset()
    {
        GetComponent<Collider2D>().isTrigger = true;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("CHECKPOINT TOUCHED " + gameObject.name);

        if (raceManager == null)
            return;
        
        if (isFinishLine)
        {
            raceManager.PlayerCrossedFinishLine(other);
        }
        else
        {
            raceManager.PlayerCrossedCheckpoint(
                checkpointIndex,
                other
                );
        }
    }
}
