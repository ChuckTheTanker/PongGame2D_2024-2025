using UnityEngine;

public class Homework5Script1 : MonoBehaviour
{
    //Lini care pot fi modificate: 6, 7, 17, 18, 20
    public Rigidbody2D _rigidbody;
    public string _nameToDisplay = "Stefan";
    private Vector2 _newPosition = Vector2.zero;

    private void Start()
    {
        Debug.Log("Player name: " + _nameToDisplay);
    }

    void MoveObjectToPosition()
    {
        _rigidbody.MovePosition(_newPosition);
        if(_rigidbody.position.y > 20)
        {
            _rigidbody.MovePosition(new Vector2(_rigidbody.position.y, 20));
        }
    }
}
