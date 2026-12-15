using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MissionDemolition : MonoBehaviour
{
    [Header("Inscribed")]
    public GameObject[] castles;
    public Vector3 castlePos = new Vector3(10, -9.5f, 0);

    [Header("Dynamic")]
    public int level = 0;
    public GameObject castle;

    private bool changingLevel = false;

    void Start()
    {
        StartLevel();
    }

    void Update()
    {
        if (Goal.goalMet && !changingLevel)
        {
            changingLevel = true;
            Invoke("NextLevel", 2f);
        }
    }

    void StartLevel()
    {
        if (castle != null)
        {
            Destroy(castle);
        }

        GameObject[] projectiles =
            GameObject.FindGameObjectsWithTag("Projectile");

        foreach (GameObject projectile in projectiles)
        {
            Destroy(projectile);
        }

        Goal.goalMet = false;
        changingLevel = false;

        castle = Instantiate(castles[level]);
        castle.transform.position = castlePos;

        Debug.Log("Level " + (level + 1));
    }

    void NextLevel()
    {
        level++;

        if (level >= castles.Length)
        {
            Debug.Log("You Win!");
            return;
        }

        StartLevel();
    }
}