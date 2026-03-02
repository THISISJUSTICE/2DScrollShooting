using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    public GameObject enemyLPrefab, enemyMPrefab, enemySPrefab;
    public GameObject itemCoinPrefab, itemPowerPrefab, itemBoomPrefab;
    public GameObject[] playerBulletPrefab;
    public GameObject enemyBulletAPrefab, enemyBulletBPrefab;
    public GameObject followerBulletPrefab;
    public GameObject bossBulletAPrefab, bossBulletBPrefab;
    public GameObject bossPrefab;
    public GameObject onDamagedExplosionPrefab;

    GameObject[] enemyL, enemyM, enemyS;
    GameObject[] itemCoin, itemPower, itemBoom;
    GameObject[] playerBulletA, playerBulletB, playerBulletC, playerBulletD;
    GameObject[] enemyBulletA, enemyBulletB;
    GameObject[] targetPool;
    GameObject[] followerBullet;
    GameObject[] bossBulletA, bossBulletB;
    GameObject[] boss;
    GameObject[] onDamagedExplosion;

    private void Awake()
    {
        enemyL = new GameObject[50];
        enemyM = new GameObject[50];
        enemyS = new GameObject[20];

        itemCoin = new GameObject[70];
        itemPower = new GameObject[40];
        itemBoom = new GameObject[40];

        playerBulletA = new GameObject[40];
        playerBulletB = new GameObject[40];
        playerBulletC = new GameObject[70];
        playerBulletD = new GameObject[40];

        enemyBulletA = new GameObject[80];
        enemyBulletB = new GameObject[100];

        followerBullet = new GameObject[40];

        bossBulletA = new GameObject[70];
        bossBulletB = new GameObject[200];

        boss = new GameObject[10];

        onDamagedExplosion = new GameObject[50];

        Generate();
    }

    void Generate()
    {
        for (int i = 0; i < enemyL.Length; i++)
        {
            enemyL[i] = Instantiate(enemyLPrefab);
            enemyL[i].SetActive(false);
        }
        for (int i = 0; i < enemyM.Length; i++)
        {
            enemyM[i] = Instantiate(enemyMPrefab);
            enemyM[i].SetActive(false);
        }
        for (int i = 0; i < enemyS.Length; i++)
        {
            enemyS[i] = Instantiate(enemySPrefab);
            enemyS[i].SetActive(false);
        }

        for (int i = 0; i < itemCoin.Length; i++)
        {
            itemCoin[i] = Instantiate(itemCoinPrefab);
            itemCoin[i].SetActive(false);
        }
        for (int i = 0; i < itemPower.Length; i++)
        {
            itemPower[i] = Instantiate(itemPowerPrefab);
            itemPower[i].SetActive(false);
        }
        for (int i = 0; i < itemBoom.Length; i++)
        {
            itemBoom[i] = Instantiate(itemBoomPrefab);
            itemBoom[i].SetActive(false);
        }

        for (int i = 0; i < playerBulletA.Length; i++)
        {
            playerBulletA[i] = Instantiate(playerBulletPrefab[0]);
            playerBulletA[i].SetActive(false);
        }
        for (int i = 0; i < playerBulletB.Length; i++)
        {
            playerBulletB[i] = Instantiate(playerBulletPrefab[1]);
            playerBulletB[i].SetActive(false);
        }
        for (int i = 0; i < playerBulletC.Length; i++)
        {
            playerBulletC[i] = Instantiate(playerBulletPrefab[2]);
            playerBulletC[i].SetActive(false);
        }
        for (int i = 0; i < playerBulletD.Length; i++)
        {
            playerBulletD[i] = Instantiate(playerBulletPrefab[3]);
            playerBulletD[i].SetActive(false);
        }


        for (int i = 0; i < enemyBulletA.Length; i++)
        {
            enemyBulletA[i] = Instantiate(enemyBulletAPrefab);
            enemyBulletA[i].SetActive(false);
        }
        for (int i = 0; i < enemyBulletB.Length; i++)
        {
            enemyBulletB[i] = Instantiate(enemyBulletBPrefab);
            enemyBulletB[i].SetActive(false);
        }

        for (int i = 0; i < followerBullet.Length; i++)
        {
            followerBullet[i] = Instantiate(followerBulletPrefab);
            followerBullet[i].SetActive(false);
        }

        for (int i = 0; i < bossBulletA.Length; i++)
        {
            bossBulletA[i] = Instantiate(bossBulletAPrefab);
            bossBulletA[i].SetActive(false);
        }
        for (int i = 0; i < bossBulletB.Length; i++)
        {
            bossBulletB[i] = Instantiate(bossBulletBPrefab);
            bossBulletB[i].SetActive(false);
        }

        for (int i = 0; i < boss.Length; i++)
        {
            boss[i] = Instantiate(bossPrefab);
            boss[i].SetActive(false);
        }

        for (int i = 0; i < onDamagedExplosion.Length; i++)
        {
            onDamagedExplosion[i] = Instantiate(onDamagedExplosionPrefab);
            onDamagedExplosion[i].SetActive(false);
        }

    }

    public GameObject MakeObj(string type)
    {
        CheckType(type);

        for (int i = 0; i < targetPool.Length; i++)
        {
            if (!targetPool[i].activeSelf)
            {
                targetPool[i].SetActive(true);
                return targetPool[i];
            }
        }

        return null;
    }

    public GameObject[] GetPool(string type)
    {
        CheckType(type);
        return targetPool;
    }

    void CheckType(string type)
    {
        switch (type)
        {
            case "EnemyL":
                targetPool = enemyL;
                break;
            case "EnemyM":
                targetPool = enemyM;
                break;
            case "EnemyS":
                targetPool = enemyS;
                break;

            case "ItemCoin":
                targetPool = itemCoin;
                break;
            case "ItemPower":
                targetPool = itemPower;
                break;
            case "ItemBoom":
                targetPool = itemBoom;
                break;

            case "PlayerBullet0":
                targetPool = playerBulletA;
                break;
            case "PlayerBullet1":
                targetPool = playerBulletB;
                break;
            case "PlayerBullet2":
                targetPool = playerBulletC;
                break;
            case "PlayerBullet3":
                targetPool = playerBulletD;
                break;

            case "EnemyBulletA":
                targetPool = enemyBulletA;
                break;
            case "EnemyBulletB":
                targetPool = enemyBulletB;
                break;

            case "FollowerBullet":
                targetPool = followerBullet;
                break;

            case "BossBulletA":
                targetPool = bossBulletA;
                break;
            case "BossBulletB":
                targetPool = bossBulletB;
                break;
            case "Boss":
                targetPool = boss;
                break;
            case "DamagedExplosion":
                targetPool = onDamagedExplosion;
                break;
        }
    }
}
