using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    public float _timeAlive = 5f;
    public float _currentTime = 0f;
    public float _movespeed = 3f;
    public Vector2 _direction = new Vector2();
    // Update is called once per frame
    void Update()
    {
        transform.Translate(_direction * _movespeed*Time.deltaTime);
        _currentTime += Time.deltaTime;
        if(_currentTime>_timeAlive)
        {
            Destroy(gameObject);
        }
    }
}
