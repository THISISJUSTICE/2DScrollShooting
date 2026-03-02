using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Follwer : MonoBehaviour
{
    public float maxShotDelay, curShotDelay;
    public int followDelay;

    public ObjectManager objMan;
    public Vector3 followPos;
    public Transform parent;
    public Queue<Vector3> parentPos;

    private void Awake()
    {
        //Queue = First Input First Output(FIFO)
        parentPos = new Queue<Vector3>();
    }
    void Update()
    {
        Watch();
        Follow();
        FIre();
        Reload();
    }

    private void Watch()
    {
        //Input Position
        if (!parentPos.Contains(parent.position))
            parentPos.Enqueue(parent.position);

        //Output Position
        if (parentPos.Count > followDelay)
            followPos = parentPos.Dequeue();
        else if (parentPos.Count < followDelay)
            followPos = parent.position;
    }

    private void Follow()
    {
        transform.position = followPos;
    }

    void FIre()
    {
        if (!Input.GetButton("Fire1")) return;
        if (curShotDelay < maxShotDelay) return;

        GameObject bullet = objMan.MakeObj("FollowerBullet");
        bullet.transform.position = transform.position;
        Rigidbody2D rigid = bullet.GetComponent<Rigidbody2D>();
        rigid.AddForce(Vector2.up * 10, ForceMode2D.Impulse);

        curShotDelay = 0;
    }

    void Reload()
    {
        curShotDelay += Time.deltaTime;
    }
}
