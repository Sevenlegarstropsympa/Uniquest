using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using Unity.Cinemachine;

public class Transition : MonoBehaviour
{
    [SerializeField] PolygonCollider2D limitmap;
    CinemachineConfiner2D confiner;
    [SerializeField] Direction direction;

    enum Direction {  Up, Down, Left, Right }

    private void Awake()
    {
        confiner = FindFirstObjectByType<CinemachineConfiner2D>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            confiner.BoundingShape2D = limitmap;
            UpdatePlayerPosition(collision.gameObject);
        }
    }

    private void UpdatePlayerPosition(GameObject player)
    {
        Vector3 newPosition = player.transform.position;
        switch(direction)
        {
            case Direction.Up:
                newPosition.y += 3;
                break;
            case Direction.Down:
                newPosition.y -= 3;
                break;
            case Direction.Left:
                newPosition.x += 3;
                break;
            case Direction.Right:
                newPosition.x -= 3;
                break;
        }
        player.transform.position = newPosition;
    }

}