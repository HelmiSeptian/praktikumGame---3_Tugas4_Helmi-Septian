using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPC : MonoBehaviour
{
    public float speed = 2f;
    public float waitTime = 1f;

    private Vector2 targetPos;
    private bool isWaiting = false;
    // Start is called before the first frame update
    void Start()
    {
        SetNewTarget();
    }

    // Update is called once per frame
    void Update()
    {
        if (!isWaiting)
        {
            transform.position = Vector2.MoveTowards(
                transform.position,
                targetPos,
                speed * Time.deltaTime
            );

            if (Vector2.Distance(transform.position, targetPos) < 0.1f)
            {
                StartCoroutine(Wait());
            }
        }

    }

    void SetNewTarget()
    {
        float randomX = Random.Range(-1f, 1f);
        float randomY = Random.Range(-1f, 1f);
        targetPos = new Vector2(randomX, randomY);
    }

    IEnumerator Wait()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waitTime);
        SetNewTarget();
        isWaiting = false;
    }

}
