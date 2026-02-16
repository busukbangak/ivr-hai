using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

public class ToyDispenser : MonoBehaviour
{

    public GameObject Toy, Toys, Spawnpoint;

    // Start is called before the first frame update
    void Start()
    {
        Init();
    }

    // Update is called once per frame
    void Update()
    {
        if (Spawnpoint.transform.childCount == 0 && GameManager.Instance.State == GameState.Toss) SpawnToy();
    }

    public void SpawnToy()
    {
        var toy = Instantiate(Toy, null);
        toy.transform.position = Spawnpoint.transform.position;
        toy.transform.parent = Spawnpoint.transform;
        toy.GetComponent<Rigidbody>().isKinematic = true;
    }

    public void Init()
    {
        var toy = GameManager.Instance?.Dog?.Toy;

        if (GameManager.Instance.State == GameState.Fetch)
        {
            Toys.SetActive(false);

            if (toy) toy.transform.parent = null;

            if (Spawnpoint.transform.childCount >= 0)
            {
                foreach (Transform transform in Spawnpoint.transform)
                {
                    GameObject.Destroy(transform.gameObject);
                }
            }
        }
        else
        {
            Toys.SetActive(true);

            if (toy) toy.SetActive(false);
        }
    }
}

