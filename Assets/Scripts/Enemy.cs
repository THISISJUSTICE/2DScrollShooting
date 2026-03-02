using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public string enemyName;
    public int life, enemyScore;
    public int itemDropRange, coinDrop, powerDrop, boomDrop;
    public int patternIndex, curPatternCount;
    public int[] maxPetternCount;
    public float maxShotDelay, curShotDelay;
    public float speed;
    public float rushPos, coloerCha, rushScale;
    public bool isOnRush;
    int setLife;
    int arcBullet, roundBullet;
    float posX, posY, posZ;

    public Sprite[] sprites;
    public GameObject player;
    public ObjectManager objMan;
    public GameManager gameMan;
    SpriteRenderer sprRen;
    Animator anim;
    Rigidbody2D rigid;

    private void Awake()
    {
        sprRen = GetComponent<SpriteRenderer>();
        rigid = GetComponent<Rigidbody2D>();
        setLife = life;

        if (enemyName == "Boss")
        {
            anim = GetComponent<Animator>();
        }
    }

    private void OnEnable()
    {
        life = setLife;
        gameObject.transform.rotation = Quaternion.identity;

        switch (enemyName)
        {
            case "S":
                if (setLife < 100) 
                {
                    setLife += 10;
                    itemDropRange += 10;
                    curShotDelay -= 0.06f;
                }
                break;
            case "M":
                if (setLife < 300)
                {
                    setLife += 50;
                    speed++;
                }
                break;
            case "L":
                if (setLife < 800)
                {
                    setLife += 100;
                    itemDropRange += 5;
                    curShotDelay -= 0.3f;
                }
                break;
            case "Boss":
                Invoke("Stop", 2);
                break;
        }
    }

    void Stop()
    {
        if (!gameObject.activeSelf) return;
        rigid.velocity = Vector2.zero;

        posX = gameObject.transform.position.x;
        posY = gameObject.transform.position.y;
        posZ = gameObject.transform.position.z;

        Invoke("Think", 1);
    }

    void Think()
    {
        int ran = Random.Range(0, 2);
        if (patternIndex > 1) ran = 0;

        isOnRush = false;
        curPatternCount = 0; arcBullet = 0;
        gameObject.transform.localScale = new Vector3(1, 1, 1);
        CancelInvoke();

        if (ran == 0) patternIndex = Random.Range(0, 2);
        else patternIndex = Random.Range(2, 4);


        switch (patternIndex)
        {
            case 0:
                FireForward();
                break;
            case 1:
                anim.SetTrigger("OnRush");
                isOnRush = true;
                Rush();
                break;
            case 2:
                FireArc();
                break;
            case 3:
                roundBullet = 44;
                FireAround();
                break;
        }
    }

    void FireForward()
    {
        if (!gameObject.activeSelf) return;

        //앞으로 4발 발사
        BulletPosition("BossBulletA", 0.6f, 10, 1);
        BulletPosition("BossBulletA", 0.9f, 10, 1);
        BulletPosition("BossBulletA", -0.6f, 10, 1);
        BulletPosition("BossBulletA", -0.9f, 10, 1);

        //Pattern Counting
        curPatternCount++;
        Invoke("FireShot", 1);
    }

    void FireShot()
    {
        if (!gameObject.activeSelf) return;
        
        //샷건
        for (int i = 0; i < 6; i++)
        {
            int ranPower = Random.Range(20, 25);
            BulletPosition("BossBulletB", 0, ranPower, 2);
        }

        if (curPatternCount < maxPetternCount[patternIndex])
            Invoke("FireForward", 1);

        else
            Invoke("Think", 2);
    }

    public void Rush()
    {
        if (isOnRush)
        {
            gameObject.transform.position = new Vector3(posX, posY + rushPos, posZ);
            gameObject.transform.localScale = new Vector3(rushScale, rushScale, 1);
            sprRen.color = new Color(1, coloerCha, coloerCha, 1);
            Invoke("Rush", 0.001f);
        }
        else 
        {         
            Invoke("Think", 1);
        }
    }

    void FireArc()
    {
        if (!gameObject.activeSelf) return;

        //곡선 공격
        BulletPosition("EnemyBulletB", 0, 7, 3);

        curPatternCount++;
        if (curPatternCount < maxPetternCount[patternIndex])
            Invoke("FireArc", 0.07f);
        else
            Invoke("Think", 2);
    }

    void FireAround()
    {
        if (!gameObject.activeSelf) return;

        //전체 공격
        for (int i = 0; i < roundBullet; i++)
        {
            BulletPosition("BossBulletB", 0, 3, 4);
        }

        curPatternCount++;
        roundBullet = roundBullet == 44 ? 45 : 44;
        if (curPatternCount < maxPetternCount[patternIndex])
            Invoke("FireAround", 0.7f);
        else
            Invoke("Think", 3);
    }
        
    void Update()
    {
        if (enemyName == "Boss")
            return;
        FIre();
        Reload();
    }

    void FIre()
    {
        if (curShotDelay < maxShotDelay)
            return;

        if (enemyName == "S")
        {
            maxShotDelay = 1f;
            BulletPosition("EnemyBulletA", 0, 7, 0);
        }

        if (enemyName == "L")
        {
            maxShotDelay = 1.5f;
            BulletPosition("EnemyBulletB", 0.35f, 10, 0);
            BulletPosition("EnemyBulletB", -0.35f, 10, 0);
        }

        curShotDelay = 0;
    }

    void Reload()
    {
        curShotDelay += Time.deltaTime;
    }

    void BulletPosition(string bulletType, float sidePosition, int bulletPower, int mode)
    {
        GameObject bullet = objMan.MakeObj(bulletType);
        bullet.transform.position = transform.position + Vector3.right * sidePosition;
        Rigidbody2D rigid = bullet.GetComponent<Rigidbody2D>();
        Vector3 dirVec = player.transform.position - (transform.position + Vector3.right * sidePosition);

        switch (mode)
        {
            case 0:
                rigid.AddForce(dirVec.normalized * bulletPower, ForceMode2D.Impulse);
                break;
            case 1:
                bullet.transform.position += Vector3.down * 1.3f;
                rigid.AddForce(Vector2.down * bulletPower, ForceMode2D.Impulse);
                break;
            case 2:
                bullet.transform.position += Vector3.down * 1.1f;
                Vector3 ranVec = new Vector3(Random.Range(-0.5f, 0.5f), Random.Range(1.5f, 1.6f), 0);
                dirVec += ranVec;
                rigid.AddForce(dirVec.normalized * bulletPower, ForceMode2D.Impulse);
                break;
            case 3:
                bullet.transform.position += Vector3.down * 1.1f;
                dirVec = new Vector3(Mathf.Sin(Mathf.PI * 10 * arcBullet/99), -1,0);
                rigid.AddForce(dirVec.normalized * bulletPower, ForceMode2D.Impulse);
                arcBullet++;
                break;
            case 4:
                dirVec = new Vector3(Mathf.Cos(Mathf.PI * 2 * arcBullet / roundBullet), Mathf.Sin(Mathf.PI * 2 * arcBullet / roundBullet), 0);
                rigid.AddForce(dirVec.normalized * bulletPower, ForceMode2D.Impulse);
                Vector3 rotVec = Vector3.forward * 360 * arcBullet / roundBullet + Vector3.forward * 90;
                bullet.transform.Rotate(rotVec);
                arcBullet++;
                break;
        }
    }

    public void OnHit(int dmg)
    {
        if (life <= 0) return;

        life -= dmg;
        if (enemyName == "Boss")
        {
            if (!isOnRush) anim.SetTrigger("OnHit");
        }
        else
        {
            sprRen.sprite = sprites[1];
            Invoke("ReturnSprite", 0.1f);
        }

        if (life <= 0) {
            Player playerLogic = player.GetComponent<Player>();
            playerLogic.score += enemyScore;

            //Random Ration Item Drop
            int ran = enemyName == "Boss" ? 0 : Random.Range(0, itemDropRange);
            if (ran < coinDrop) //Coin
            {
                GameObject itemCoin = objMan.MakeObj("ItemCoin");
                itemCoin.transform.position = transform.position;
            }

            else if (ran < powerDrop)//Power
            {
                GameObject itemPower = objMan.MakeObj("ItemPower");
                itemPower.transform.position = transform.position;
            }

            else if (ran < boomDrop) //Boom
            {
                GameObject itemBoom = objMan.MakeObj("ItemBoom");
                itemBoom.transform.position = transform.position;
            }

            gameMan.CallExplosion(transform.position, enemyName);
            gameObject.SetActive(false);

            //Game Clear
            if (enemyName == "Boss")
            {
                gameMan.StageEnd();
            }
        }
    }

    void ReturnSprite()
    {
        sprRen.sprite = sprites[0];
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "BorderBullet" && enemyName != "Boss")
        {
            gameObject.SetActive(false);
        }
        else if (collision.gameObject.tag == "PlayerBullet")
        {
            Bullet bullet = collision.gameObject.GetComponent<Bullet>();
            OnHit(bullet.dmg);
            collision.gameObject.SetActive(false);
        }
    }
}
