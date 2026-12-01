using UnityEngine;

public class RaceManager : MonoBehaviour // класс рм, кот насл возможн мв, енум - перечисление
{
    public enum RaceState //состояния гонки
    {
        Waiting,
        Racing,
        Finished
    }

    [Header("Race Settings")]
    [SerializeField] private int totalLaps = 3; //сериализеФиелд - с помощью юнити можно менять значение приват или публик

    [SerializeField] private int checkpointCount = 3;

    [SerializeField] private Rigidbody2D playerCar;

    [Header("Debug")] // показыает заголовок  в инспектор
    [SerializeField] private bool debugKeyboardControls = true;

    private RaceState state = RaceState.Waiting;

    private int currentLap = 1;
    private int nextCheckpointIndex = 0;
    private float elapsedTime = 0f; // флоат коуз 0,0, а не 0

    public RaceState State => state;
    public int CurrentLap => currentLap;
    public int TotalLaps => totalLaps;
    public float ElapsedTime => elapsedTime;
    public bool IsRaceRunning => state == RaceState.Racing;
    public bool IsRaceFinished => state == RaceState.Finished;

    public string FormattedTime
    {
        get
        {
            int minutes = Mathf.FloorToInt(elapsedTime / 60f);

            float seconds = elapsedTime - minutes * 60f;

            return $"{minutes:00}:{seconds:00.000}";
        }
    }

    private void Update() //воид - ничене возвращает, ЮПДАЙТ - вызывает каждый кадр
    {
        if (state == RaceState.Racing)
        {
            elapsedTime += Time.deltaTime; //таймер типо
        }

        if (!debugKeyboardControls)
            return;

        if (Input.GetKeyDown(KeyCode.Return))
        {
            StartRace();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            ResetRace();
        }
    }

    public void SetTotalLaps(int laps)
    {
        if (state != RaceState.Waiting)
        {
            Debug.LogWarning("Cannot change laps during a race.");
            return;
        }

        if (laps != 3 && laps != 5 && laps != 7 && laps != 10)
        {
            Debug.LogWarning("Aviable race lengths: 3, 5, 7 or 10 laps.");
            return;
        }

        totalLaps = laps;

        Debug.Log("Race length set to " + totalLaps + " laps."); //дебуг.лог -вывод в консоль
    }

    public void StartRace()
    {
        if (state != RaceState.Waiting)
            return;

        if (playerCar == null)
        {
            Debug.LogError("Player Car Rigidbody2D is not assigned!");
            return;
        }

        currentLap = 1;
        nextCheckpointIndex = 0;
        elapsedTime = 0f;

        state = RaceState.Racing;

        Debug.Log("RACE STARTED!");
        Debug.Log("Lap 1/" + totalLaps);
    }

    public void ResetRace()
    {
        state = RaceState.Waiting;

        currentLap = 1;
        nextCheckpointIndex = 0;
        elapsedTime = 0f;

        Debug.Log("Race reset.");
    }

    public void PlayerCrossedCheckpoint(int checkpointindex, Collider2D other)
    {
        if (state != RaceState.Racing)
            return;
        if (!IsPlayer(other))
            return;

        if (checkpointindex < 0 || checkpointindex >= checkpointCount)
        {
            Debug.LogWarning("Invalid checkpoint index.");
            return;
        }

        if (checkpointindex != nextCheckpointIndex)
            return;

        nextCheckpointIndex++;
    }

    public void PlayerCrossedFinishLine(Collider2D other)
    {

        if (state != RaceState.Racing)
        {
            Debug.Log("2. Race is NOT running!");
            return;
        }

        if (!IsPlayer(other))
        {
            Debug.Log("3. This is NOT the player!");
            return;
        }

        if (nextCheckpointIndex < checkpointCount)
        {
            Debug.Log("4. Not all checkpoints passed!");
            return;
        }

        if (currentLap < totalLaps)
        {
            currentLap++;
            nextCheckpointIndex = 0;

            Debug.Log("5. LAP " + currentLap + "/" + totalLaps);
        }
        else
        {
            Debug.Log("6. FINISHING RACE!");
            FinishRace();
        }
    }

    private bool IsPlayer(Collider2D other)
    {
        return other != null &&
            playerCar != null &&
            other.attachedRigidbody == playerCar;
    }

    private void FinishRace()
    {
        state = RaceState.Finished;

        Debug.Log("RACE FINISHED!");

        Debug.Log("Final time: " + FormattedTime);
    }
}
