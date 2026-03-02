using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.IO;

public class GameManager : MonoBehaviour
{
    public float nextSpawnDelay, curSpawnDelay;
    public string[] enemyObjects;
    public int stage;
    public int beforeEnemy;
    public int spawnIndex;
    public bool spawnEnd;


    public Transform[] spawnPoints;
    public GameObject player;
    public Text scoreText;
    public Image[] lifeIcon;
    public Image[] boomIcon;
    public Image[] powerIcon;
    public GameObject gameOverSet;
    public ObjectManager objMan;
    public SpriteRenderer playerSprRen;
    public List<Spawn> spawnList;
    public Animator stageAnim, clearAnim, fadeAnim;
    public Transform playerPos;

    private void Awake()
    {
        enemyObjects = new string[] { "EnemyS", "EnemyM", "EnemyL", "Boss" };
        spawnList = new List<Spawn>();
        StageStart();
    }

    public void StageStart()
    {
        //Stage UI Load
        stageAnim.SetTrigger("On");
        stageAnim.GetComponent<Text>().text = "STAGE " + stage + "\nSTART";
        clearAnim.GetComponent<Text>().text = "STAGE " + stage + "\nCLEAR!!";
        //Enemy Spawn File Read
        ReadSpawnFile();
        player.transform.position = playerPos.position;

        //Fade In
        fadeAnim.SetTrigger("In");
    }

    public void StageEnd()
    {
        //Clear UI Load
        clearAnim.SetTrigger("On");
        
        //Fade Out
        fadeAnim.SetTrigger("Out");
        //Player Reposition
        player.transform.position = playerPos.position;

        //Stage Increament
        stage++;
        if (stage > 2)
            Invoke("GameOver", 5);
        else
            Invoke("StageStart", 5);
    }

    void ReadSpawnFile()
    {
        //변수 초기화
        spawnList.Clear();
        spawnIndex = 0;
        spawnEnd = false;
        

        TextAsset textFile = Resources.Load("Stage " + stage) as TextAsset;
        StringReader strRea = new StringReader(textFile.text);

        while (strRea != null) 
        {
            string line = strRea.ReadLine();

            if (line == null)
            {
                break;
            }

            //리스폰 데이터 생성
            Spawn spawnData = new Spawn();
            spawnData.delay = float.Parse(line.Split(',')[0]);
            spawnData.type = line.Split(',')[1];
            spawnData.point = int.Parse(line.Split(',')[2]);
            spawnList.Add(spawnData);
        }

        //파일 닫기
        strRea.Close();

        nextSpawnDelay = spawnList[0].delay;
    }

    private void Update()
    {
        curSpawnDelay += Time.deltaTime;

        if (curSpawnDelay > nextSpawnDelay && !spawnEnd)
        {
            SpawnEnemy();
            curSpawnDelay = 0;
        }

        //UI
        Player playerLogic = player.GetComponent<Player>();
        scoreText.text = string.Format("{0:n0}", playerLogic.score);
    }

    void SpawnEnemy()
    {
        float semiPos = 1f;
        int enemyIndex = 0;
        int enemyPoint = spawnList[spawnIndex].point;

        switch (spawnList[spawnIndex].point)
        {
            case 1:
                enemyPoint = Random.Range(0, 4);
                beforeEnemy = enemyPoint;
                break;
            case 2:
                enemyPoint = beforeEnemy;
                break;
            case 3:
                enemyPoint = Random.Range(5, 8);
                beforeEnemy = enemyPoint;
                break;
            case 4:
                enemyPoint = 2;
                break;
        }

        switch (spawnList[spawnIndex].type)
        {
            case "S":
                enemyIndex = 0;
                break;
            case "M":
                enemyIndex = 1;
                break;
            case "L":
                enemyIndex = 2;
                break;
            case "B":
                enemyIndex = 3;
                break;
        }        

        if (enemyIndex == 2)
        {
            semiPos = 0.9f;
        }

        GameObject enemy = objMan.MakeObj(enemyObjects[enemyIndex]);
        enemy.transform.position = spawnPoints[enemyPoint].position * semiPos;

        Rigidbody2D rigid = enemy.GetComponent<Rigidbody2D>();
        Enemy enemyLogic = enemy.GetComponent<Enemy>();
        enemyLogic.player = player;
        enemyLogic.objMan = objMan;
        enemyLogic.gameMan = this;


        //Right
        if (enemyPoint == 5 || enemyPoint == 6)
        {
            if(enemyIndex == 1)
                enemy.transform.Rotate(Vector3.back * 60);
            else if (enemyIndex == 2)
                enemy.transform.Rotate(Vector3.back * 90);
            rigid.velocity = new Vector2(enemyLogic.speed * (-1), -1);
        }
        //Left
        else if (enemyPoint == 7 || enemyPoint == 8)
        {
            if (enemyIndex == 1)
                enemy.transform.Rotate(Vector3.forward * 60);
            else if (enemyIndex == 2)
                enemy.transform.Rotate(Vector3.forward * 90);
            rigid.velocity = new Vector2(enemyLogic.speed, -1);
        }
        //Front
        else
        {
            rigid.velocity = new Vector2(0, enemyLogic.speed*(-1));
        }

        //리스폰 인덱스 증가
        spawnIndex++;
        if (spawnIndex == spawnList.Count) 
        {
            spawnEnd = true;
            return;
        }

        nextSpawnDelay = spawnList[spawnIndex].delay;
    }

    public void UpdateLifeIcon(int life)
    {
        for (int index = 0; index < 3; index++)
        {
            lifeIcon[index].color = new Color(1, 1, 1, 0);
        }

        for (int index = 0; index < life; index++)
        {
            lifeIcon[index].color = new Color(1, 1, 1, 1); 
        }
    }

    public void UpdateBoomIcon(int boom)
    {
        for (int index = 0; index < 3; index++)
        {
            boomIcon[index].color = new Color(1, 1, 1, 0);
        }

        for (int index = 0; index < boom; index++)
        {
            boomIcon[index].color = new Color(1, 1, 1, 1);
        }
    }

    public void UpdatePowerIcon(int power)
    {
        if (power < 8)
        {
            for (int index = 0; index < 7; index++)
            {
                powerIcon[index].color = new Color(1, 1, 1, 0);
            }

            for (int index = 0; index < power; index++)
            {
                powerIcon[index].color = new Color(1, 1, 1, 1);
            }
        }
    }

    public void RespawnPlayer()
    {
        player.transform.position = Vector3.down * 4;
        playerSprRen.color = new Color(0.6f, 0.4f, 0.4f, 0.6f);
        Invoke("RespawnPlayerExe", 1f);
    }
    void RespawnPlayerExe()
    {
        Player playerLogic = player.GetComponent<Player>();
        playerSprRen.color = new Color(1, 1, 1, 1);
        playerLogic.isDamaged = false;
    }

    public void CallExplosion(Vector3 pos, string type)
    {
        GameObject damExplosion = objMan.MakeObj("DamagedExplosion");
        DamagedExplosion damExLogic = damExplosion.GetComponent<DamagedExplosion>();

        damExplosion.transform.position = pos;
        damExLogic.StartExplosion(type);
    }

    public void GameOver()
    {
        gameOverSet.SetActive(true);
        player.SetActive(false);
    }

    public void GameRetry()
    {
        SceneManager.LoadScene(0);
    }
}
