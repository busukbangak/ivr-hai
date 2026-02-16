using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public enum GameState
{
    Fetch,
    Toss
}

public class GameManager : MonoBehaviour
{

    public static GameManager Instance { get; private set; }

    public GameState State;

    public Dog Dog;

    public Player Player;

    public ToyDispenser ToyDispenser;

    public GameObject TossedToysContainer;

    public Highlighter Highlighter;

    public GameObject[] TossSpots;

    public GameObject[] FetchSpots;

    public GameObject[] PatrolSpots;

    private void Awake()
    {
        // If there is an instance, and it's not me, delete myself.

        if (Instance != null && Instance != this)
        {
            Destroy(this);
        }
        else
        {
            Instance = this;
        }
    }

    void Update()
    {
        switch (State)
        {
            case GameState.Fetch:
                if (Highlighter.transform.parent.name == "Misc")
                {
                    var randomFetchSpot = FetchSpots[Random.Range(0, FetchSpots.Length)];
                    Highlighter.transform.position = new Vector3(randomFetchSpot.transform.position.x, Highlighter.transform.position.y, randomFetchSpot.transform.position.z);
                    Highlighter.transform.parent = randomFetchSpot.transform;
                }
                if (Highlighter.IsHit)
                {
                    Highlighter.GetComponent<MeshRenderer>().enabled = false;
                    if (Dog.State == DogState.Idle)
                    {
                        Highlighter.IsHit = false;
                        Highlighter.GetComponent<MeshRenderer>().enabled = true;
                        while (true)
                        {
                            var randomFetchSpot = FetchSpots[Random.Range(0, FetchSpots.Length)];
                            if (Highlighter.transform.parent == randomFetchSpot.transform) continue;
                            Highlighter.transform.position = new Vector3(randomFetchSpot.transform.position.x, Highlighter.transform.position.y, randomFetchSpot.transform.position.z);
                            Highlighter.transform.parent = randomFetchSpot.transform;
                            break;
                        }
                    }

                }
                break;
            case GameState.Toss:
                if (Highlighter.transform.parent.name == "Misc")
                {
                    var randomTossSpot = TossSpots[Random.Range(0, TossSpots.Length)];
                    Highlighter.transform.position = new Vector3(randomTossSpot.transform.position.x, Highlighter.transform.position.y, randomTossSpot.transform.position.z);
                    Highlighter.transform.parent = randomTossSpot.transform;
                }
                if (Highlighter.IsHit)
                {
                    Highlighter.IsHit = false;
                    while (true)
                    {
                        var randomTossSpot = TossSpots[Random.Range(0, TossSpots.Length)];
                        if (Highlighter.transform.parent == randomTossSpot.transform) continue;
                        Highlighter.transform.position = new Vector3(randomTossSpot.transform.position.x, Highlighter.transform.position.y, randomTossSpot.transform.position.z);
                        Highlighter.transform.parent = randomTossSpot.transform;
                        break;
                    }
                }
                break;
        }
    }

    public void Fetch()
    {
        if (this.Dog.State == DogState.Idle && this.Dog.AttachPoint.transform.childCount == 0 && Instance.State == GameState.Fetch)
        {
            this.Dog.ChangeState(DogState.Fetch);
        }
    }

    /*     public void ToggleGameState()
        {
            State = State == GameState.Fetch ? GameState.Toss : GameState.Fetch;
            this.Dog.ChangeState(DogState.Idle);
            this.Dog.transform.position = this.Dog.DogSpawnPosition.transform.position;
            this.ToyDispenser.Init();

            foreach (Transform transform in TossedToysContainer.transform)
            {
                GameObject.Destroy(transform.gameObject);
            }
        } */
}
