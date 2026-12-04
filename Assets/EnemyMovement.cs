using JetBrains.Annotations;
using System.Collections;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    public GameObject pointA;
    public GameObject pointB;
    public float speed = 5f;
    public float delay = 1f;
    public GameObject Enemy;
    private Vector3 targetPosition;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Enemy.transform.position = pointA.transform.position;
        targetPosition = pointB.transform.position;
        StartCoroutine(MoveEnemy());
    }

    IEnumerator MoveEnemy()
    {
        while (true)
        {
            while ((targetPosition - Enemy.transform.position).sqrMagnitude > 0.01f)
            {
                Enemy.transform.position = Vector3.MoveTowards(Enemy.transform.position, targetPosition, speed * Time.deltaTime);
                yield return null;
            }
            targetPosition = targetPosition == pointA.transform.position
               ? pointB.transform.position : pointA.transform.position;
            yield return new WaitForSeconds(delay);
        }
    }
    // Update is called once per frame
    void Update()
    {
       
    }
}
