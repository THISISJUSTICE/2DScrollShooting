using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public bool isTouchTop, isTouchBottom, isTouchLeft, isTouchRight;
    public bool isDamaged, isBoomTime;
    public bool isControl, isButtonA, isButtonB;
    public bool[] joyControl;
    public float speed;
    public float maxShotDelay, curShotDelay;
    public int power, maxPower;
    public int boomSkill, maxBoomSkill;
    public int life, score;
    
    public GameObject explosion;
    public GameManager gameMan;
    public ObjectManager objMan;
    public GameObject[] followers;

    Animator playerAnim;

    private void Awake()
    {
        playerAnim = GetComponent<Animator>();
    }

    void Update()
    {
        Move();
        FIre();
        Bomb();
        Reload();
    }

    public void JoyPanel(int type)
    {
        for (int i = 0; i < 9; i++)
        {
            joyControl[i] = i == type;
        }
    }

    public void JoyDown()
    {
        isControl = true;
    }
    public void JoyUp()
    {
        isControl = false;
    }

    private void Move()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        if(joyControl[0]) { h = -1; v = 1; }
        if (joyControl[1]) { h = 0; v = 1; }
        if (joyControl[2]) { h = 1; v = 1; }
        if (joyControl[3]) { h = -1; v = 0; }
        if (joyControl[4]) { h = 0; v = 0; }
        if (joyControl[5]) { h = 1; v = 0; }
        if (joyControl[6]) { h = -1; v = -1; }
        if (joyControl[7]) { h = 0; v = -1; }
        if (joyControl[8]) { h = 1; v = -1; }

        if ((h == 1 && isTouchRight) || (h == -1 && isTouchLeft)) h = 0;
        if ((v == 1 && isTouchTop) || (v == -1 && isTouchBottom)) v = 0;

        Vector3 curPos = transform.position;
        Vector3 nextPos = new Vector3(h, v, 0) * speed * Time.deltaTime;

        transform.position = curPos + nextPos;

        //Animation
        if (Input.GetButtonDown("Horizontal") || Input.GetButtonUp("Horizontal") || isControl)
        {
            playerAnim.SetInteger("AnimationInput", (int)h);
        }
    }


    public void ButtonADown()
    {
        isButtonA = true;
    }

    public void ButtonAUp()
    {
        isButtonA = false;
    }

    public void ButtonBDown()
    {
        isButtonB = true;
    }

    void FIre()
    {
        //if (!isButtonA) return;
        //if (Input.GetButton("Fire1")) return;

        if (curShotDelay < maxShotDelay) return;

        switch (power)
        {
            case 1:
                //Power One
                maxShotDelay = 0.1f;
                BulletPosition("PlayerBullet0", 0, 10);
                break;
            case 2:
                //Power Two
                maxShotDelay = 0.09f;
                BulletPosition("PlayerBullet0", 0.2f, 11);
                BulletPosition("PlayerBullet0", -0.2f, 11);
                break;
            case 3:
                //Power Three
                maxShotDelay = 0.09f;
                BulletPosition("PlayerBullet1", 0, 11);
                BulletPosition("PlayerBullet0", 0.3f, 11);
                BulletPosition("PlayerBullet0", -0.3f, 11);
                break;
            case 4:
                //Power Four
                maxShotDelay = 0.07f;
                BulletPosition("PlayerBullet1", 0.3f, 12);
                BulletPosition("PlayerBullet1", -0.3f, 12);
                break;
            case 5:
                //Power Five
                maxShotDelay = 0.01f;
                BulletPosition("PlayerBullet2", 0, 20);
                break;
            case 6:
                //Power Six
                maxShotDelay = 0.03f;
                BulletPosition("PlayerBullet2", 0, 30);
                BulletPosition("PlayerBullet1", 0.3f, 15);
                BulletPosition("PlayerBullet1", -0.3f, 15);
                break;
            default:
                //Power Seven
                maxShotDelay = 0.09f;
                BulletPosition("PlayerBullet3", 0, 15);
                break;
        }

        curShotDelay = 0;
    }

    void Reload()
    {
        curShotDelay += Time.deltaTime;
    }

    void BulletPosition(string bulletType, float sidePosition, int forcePower)
    {
        GameObject bullet = objMan.MakeObj(bulletType);
        bullet.transform.position = transform.position + Vector3.right * sidePosition;
        Rigidbody2D rigid = bullet.GetComponent<Rigidbody2D>();
        rigid.AddForce(Vector2.up * forcePower, ForceMode2D.Impulse);
    }

    void Bomb()
    {
        if (!isButtonB) return;
        //if (Input.GetButton("Fire2")) return;
        if (isBoomTime) return;
        if (boomSkill == 0) return;

        boomSkill--;
        isBoomTime = true;
        gameMan.UpdateBoomIcon(boomSkill);

        //Effect
        explosion.SetActive(true);
        Invoke("OffExplosion", 0.5f);

        //Remove Enemy
        GameObject[] enemiesL = objMan.GetPool("EnemyL");
        GameObject[] enemiesM = objMan.GetPool("EnemyM");
        GameObject[] enemiesS = objMan.GetPool("EnemyS");
        GameObject[] enemiesB = objMan.GetPool("Boss");

        for (int i = 0; i < enemiesL.Length; i++)
        {
            if (enemiesL[i].activeSelf)
            {
                Enemy enemyLogic = enemiesL[i].GetComponent<Enemy>();
                enemyLogic.OnHit(1500);
            }
        }
        for (int i = 0; i < enemiesM.Length; i++)
        {
            if (enemiesM[i].activeSelf)
            {
                Enemy enemyLogic = enemiesM[i].GetComponent<Enemy>();
                enemyLogic.OnHit(1500);
            }
        }
        for (int i = 0; i < enemiesS.Length; i++)
        {
            if (enemiesS[i].activeSelf)
            {
                Enemy enemyLogic = enemiesS[i].GetComponent<Enemy>();
                enemyLogic.OnHit(1500);
            }
        }

        for (int i = 0; i < enemiesB.Length; i++)
        {
            if (enemiesB[i].activeSelf)
            {
                Enemy enemyLogic = enemiesB[i].GetComponent<Enemy>();
                enemyLogic.OnHit(1500);
            }
        }

        //Remove Enemy Bullet
        GameObject[] enemyBulletA = objMan.GetPool("EnemyBulletA");
        GameObject[] enemyBulletB = objMan.GetPool("EnemyBulletB");
        GameObject[] bossBulletA = objMan.GetPool("BossBulletA");
        GameObject[] bossBulletB = objMan.GetPool("BossBulletB");

        for (int i = 0; i < enemyBulletA.Length; i++)
        {
            if (enemyBulletA[i].activeSelf)
            {
                enemyBulletA[i].SetActive(false);                
            }
        }
        for (int i = 0; i < enemyBulletB.Length; i++)
        {
            if (enemyBulletB[i].activeSelf)
            {
                enemyBulletB[i].SetActive(false);
            }
        }
        for (int i = 0; i < bossBulletA.Length; i++)
        {
            if (bossBulletA[i].activeSelf)
            {
                bossBulletA[i].SetActive(false);
            }
        }
        for (int i = 0; i < bossBulletB.Length; i++)
        {
            if (bossBulletB[i].activeSelf)
            {
                bossBulletB[i].SetActive(false);
            }
        }
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.tag == "Border")
        {
            switch (collision.gameObject.name)
            {
                case "Top":
                    isTouchTop = true;
                    break;
                case "Bottom":
                    isTouchBottom = true;
                    break;
                case "Left":
                    isTouchLeft = true;
                    break;
                case "Right":
                    isTouchRight = true;
                    break;
            }
        }

        else if (collision.gameObject.tag == "Enemy" || collision.gameObject.tag == "EnemyBullet")
        {
            if (isDamaged) return;
            if (power > 2)
            {
                power--;
                AddFollower();
                gameMan.UpdatePowerIcon(power);
            }
            else life--;

            isDamaged = true;

            gameMan.UpdateLifeIcon(life);
            gameMan.CallExplosion(transform.position, "P");

            if (life <= 0)
            {
                gameMan.GameOver();
            }

            else
            {
                gameMan.RespawnPlayer();
            }

            if (collision.gameObject.tag == "Enemy")
            {
                if (collision.gameObject.GetComponent<Enemy>().enemyName != "Boss")
                    collision.gameObject.SetActive(false);
            }
            else collision.gameObject.SetActive(false);
        }

        else if (collision.gameObject.tag == "Item")
        {
            Item item = collision.gameObject.GetComponent<Item>();
            switch (item.itemType)
            {
                case "Coin":
                    score += 100;
                    break;
                case "Boom":
                    if (maxBoomSkill == boomSkill) score += 200;
                    else { 
                        boomSkill++;
                        gameMan.UpdateBoomIcon(boomSkill);
                    }
                    break;
                case "Power":
                    if (maxPower == power) score += 300;
                    else
                    {
                        power++;
                        gameMan.UpdatePowerIcon(power);

                        AddFollower();
                    }
                    break;
            }

            collision.gameObject.SetActive(false);
        }
    }

    void OffExplosion()
    {
        explosion.SetActive(false);
        isBoomTime = false;
    }

    void AddFollower()
    {
        if (power < 8) followers[0].SetActive(false);
        if (power == 8)
        {
            followers[0].SetActive(true);
            followers[1].SetActive(false);
        }
        else if (power == 9)
        {
            followers[1].SetActive(true);
            followers[2].SetActive(false);
        }
        else if (power == 10)
        {
            followers[2].SetActive(true);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        switch (collision.gameObject.name)
        {
            case "Top":
                isTouchTop = false;
                break;
            case "Bottom":
                isTouchBottom = false;
                break;
            case "Left":
                isTouchLeft = false;
                break;
            case "Right":
                isTouchRight = false;
                break;
        }
    }
}