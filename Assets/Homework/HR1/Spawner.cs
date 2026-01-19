using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject _objectToSpawn;
    public Transform _spawnPoint;


    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.M))
        {
            Instantiate(_objectToSpawn, _spawnPoint);
        }
    }
}
