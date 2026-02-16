using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.XR.Interaction.Toolkit;
using Random = UnityEngine.Random;

public enum DogState
{
    Idle,
    Move,
    Fetch,
    Pickup,
    Bring,
    Wait,
}

public class Dog : MonoBehaviour
{
    public NavMeshAgent Agent;

    public GameObject Toy, Player;

    public LayerMask IsToy, IsPlayer;

    public GameObject AttachPoint;

    public Transform DogSpawnPosition;

    [HideInInspector] public DogState State;

    private float _pettingTimer, _idleTimer;

    private GameObject _currentRandomPatrolSpot;

    public Animator Animator;

    public AudioClip BarkAudioClip, StepAudioClip, PantingAudioClip, HappyNoisesAudioClip;

    private AudioSource _audioSource;

    public bool IsFetchingWithClicker = true;

    private bool _hasBarked = false;

    // Start is called before the first frame update
    void Start()
    {
        _audioSource = GetComponent<AudioSource>();

        _pettingTimer = Random.Range(2f, 6f);
        _idleTimer = Random.Range(2f, 6f);
        transform.position = DogSpawnPosition.transform.position;
        ChangeState(DogState.Idle);

        if (GameManager.Instance.State == GameState.Fetch)
        {
            Animator.SetBool("isFetchGameState", true);
        }
    }

    // Update is called once per frame
    void Update()
    {
        Debug.Log(State);
        Animator.SetBool("isToyInHand", GameManager.Instance.Player.ItemsInHand.Contains("Toy"));

        switch (State)
        {
            case DogState.Idle:

                if (GameManager.Instance.State == GameState.Toss)
                {
                    _idleTimer -= Time.deltaTime;

                    if (_idleTimer <= 2)
                    {
                        if (!_hasBarked)
                        {
                            /* _audioSource.PlayOneShot(BarkAudioClip, 0.5f); */
                            _hasBarked = true;
                        }
                    }

                    if (_idleTimer <= 0)
                    {
                        _idleTimer = Random.Range(5f, 10f);
                        ChangeState(DogState.Move);
                    }
                }
                else
                {
                    if (GameManager.Instance.Player.ItemsInHand.Contains("Toy"))
                    {
                        if (!IsFetchingWithClicker) ChangeState(DogState.Fetch);
                    }
                }

                break;
            case DogState.Move:
                if (Agent.remainingDistance < 1)
                {
                    ChangeState(DogState.Idle);
                }
                break;
            case DogState.Fetch:
                Agent.SetDestination(Toy.transform.position);

                var isToyInRange = Physics.CheckSphere(transform.position, 0.75f, IsToy);
                var hitColliders = Physics.OverlapSphere(transform.position, 0.75f, IsToy);

                if (GameManager.Instance.Player.ItemsInHand.Contains("Toy"))
                {
                    Agent.isStopped = true;
                    Animator.SetBool("isWaitForFetch", true);
                    Animator.SetBool("isMoving", false);

                    if (_audioSource.clip != PantingAudioClip)
                    {
                        PlayAudio(PantingAudioClip, 0.5f);
                    }
                }
                else
                {
                    Agent.isStopped = false;
                    Animator.SetBool("isWaitForFetch", false);
                    Animator.SetBool("isMoving", true);

                    if (_audioSource.clip != StepAudioClip)
                    {
                        PlayAudio(StepAudioClip);
                    }

                    if (isToyInRange)
                    {
                        foreach (var hitCollider in hitColliders)
                        {
                            if (hitCollider.gameObject == Toy)
                            {
                                ChangeState(DogState.Pickup);
                                break;
                            }
                        }
                    }
                }

                break;
            case DogState.Pickup:
                break;
            case DogState.Bring:
                Agent.SetDestination(new Vector3(Player.transform.position.x, -1, Player.transform.position.z));

                var isPlayerInRange = Physics.CheckSphere(transform.position, 1f, IsPlayer);

                if (isPlayerInRange)
                {
                    Agent.ResetPath();
                    ChangeState(DogState.Wait);
                }
                break;
            case DogState.Wait:

                if (Toy.transform.parent != AttachPoint.transform) Animator.SetBool("isToyInDogsMouth", false);

                XRSimpleInteractable simpleInteractable = GetComponent<XRSimpleInteractable>();
                if (simpleInteractable.isHovered)
                {
                    if (_audioSource.clip != HappyNoisesAudioClip)
                    {
                        _audioSource.loop = false;
                        PlayAudio(HappyNoisesAudioClip, 0.025f);
                    }

                    Animator.SetBool("isReward", true);
                    Animator.SetInteger("rewardSelector", Random.Range(0, 2));
                    _pettingTimer -= Time.deltaTime;

                    if (State == DogState.Wait && _pettingTimer <= 0)
                    {
                        _pettingTimer = Random.Range(3f, 6f);
                        ChangeState(DogState.Idle);
                    }
                }
                else
                {
                    if (_audioSource.clip != PantingAudioClip)
                    {
                        if (!_audioSource.isPlaying)
                        {
                            _audioSource.loop = true;
                            PlayAudio(PantingAudioClip, 0f);
                        }

                    }
                    Animator.SetBool("isReward", false);
                }
                break;
        }
    }

    public void ChangeState(DogState newState)
    {
        OnExitState();
        State = newState;
        OnEnterState();
    }

    void OnEnterState()
    {
        switch (State)
        {
            case DogState.Idle:
                Animator.SetTrigger("Idle");
                Agent.ResetPath();
                PlayAudio(PantingAudioClip, 0.5f);

                if (!IsFetchingWithClicker) Toy.GetComponent<Toy>().EnableGrab();
                break;
            case DogState.Move:
                Animator.SetTrigger("Moving");
                Animator.SetBool("isMoving", true);
                Animator.SetInteger("idleSelector", Random.Range(0, 3));
                PlayAudio(StepAudioClip);
                while (true)
                {
                    var randomPatrolSpot = GameManager.Instance.PatrolSpots[Random.Range(0, GameManager.Instance.PatrolSpots.Length)];
                    if (randomPatrolSpot == _currentRandomPatrolSpot) continue;
                    Agent.SetDestination(randomPatrolSpot.transform.position);
                    _currentRandomPatrolSpot = randomPatrolSpot;
                    break;
                }
                break;
            case DogState.Fetch:
                Animator.SetTrigger("Moving");
                Animator.SetBool("isMoving", true);
                PlayAudio(StepAudioClip);
                break;
            case DogState.Pickup:
                Animator.SetTrigger("Pickup");
                PlayAudio(PantingAudioClip, 0.5f);/* 
                _audioSource.PlayOneShot(BarkAudioClip, 0.5f); */
                break;
            case DogState.Bring:
                Animator.SetTrigger("Moving");
                Animator.SetBool("isMoving", true);
                PlayAudio(StepAudioClip);
                break;
            case DogState.Wait:
                Animator.SetTrigger("WaitForReward");
                PlayAudio(PantingAudioClip, 0f);
                if (IsFetchingWithClicker) Toy.GetComponent<Toy>().EnableGrab();
                break;
        }
    }

    void OnExitState()
    {
        switch (State)
        {
            case DogState.Idle:
                _hasBarked = false;
                break;
            case DogState.Move:
                Animator.SetBool("isMoving", false);
                break;
            case DogState.Fetch:
                Animator.SetBool("isMoving", false);
                Animator.SetBool("isWaitForFetch", false);
                break;
            case DogState.Pickup:
                Toy toy = Toy.GetComponent<Toy>();
                toy.DisableGrab();
                toy.transform.rotation = Quaternion.identity;
                toy.transform.position = Vector3.zero;
                toy.Attach(AttachPoint.transform);
                Animator.SetBool("isToyInDogsMouth", true);
                break;
            case DogState.Bring:
                Animator.SetBool("isMoving", false);
                break;
            case DogState.Wait:
                Animator.SetBool("isReward", false);
                _audioSource.loop = true;
                break;
        }
    }

    private void PlayAudio(AudioClip audioClip, float volume = 1)
    {
        _audioSource.volume = volume;
        _audioSource.clip = audioClip;
        _audioSource.Play();
    }
}
