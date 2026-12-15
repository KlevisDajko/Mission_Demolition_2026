using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public enum GameMode {
    idle,
    playing,
    levelEnd
}

public class MissionDemolition : MonoBehaviour {
    static private MissionDemolition S;

    [Header("Inscribed")]
    public Text uitLevel;
    public Text uitShots;

    public GameObject gameOverPanel;

    public GameObject levelCompleteText;

    public GameObject slingshot;
    public Vector3 castlePos;
    public GameObject[] castles;

    [Header("Dynamic")]
    public int level;
    public int levelMax;
    public int shotsTaken;
    public GameObject castle;
    public GameMode mode = GameMode.idle;
    public string showing = "Show Slingshot";

    void Start() {
        S = this;

        level = 0;
        shotsTaken = 0;
        levelMax = castles.Length;

        StartLevel();
    }

    void StartLevel() {
        // Get rid of the old castle if one exists
        if (castle != null) {
            Destroy(castle);
        }

        // Destroy old projectiles if they exist
        Projectile.DESTROY_PROJECTILES();

        // Instantiate the new castle
        castle = Instantiate<GameObject>(castles[level]);
        castle.transform.position = castlePos;

        // Reset the goal
        Goal.goalMet = false;

       UpdateGUI();

        mode = GameMode.playing;

        // Zoom out to show both
        FollowCam.SWITCH_VIEW(FollowCam.eView.both);
    }

    void UpdateGUI() {
        // Show the data in the GUITexts
        uitLevel.text = "Level: "+(level+1)+" of "+levelMax;
        uitShots.text = "Shots Taken: "+shotsTaken;
    }

    void Update() {
        UpdateGUI();

        // Check for level end
        if ((mode == GameMode.playing) && Goal.goalMet) {
            // Change mode to stop checking for level end
            mode = GameMode.levelEnd;

            levelCompleteText.SetActive(true);

            // Zoom out to show both
            FollowCam.SWITCH_VIEW(FollowCam.eView.both);

            // Start the next level in 2 seconds
            Invoke("NextLevel", 2f);
        }
    }

      void NextLevel()
{

    // Show the level completed message
    // Reference: https://docs.unity3d.com/2021.3/Documentation/ScriptReference/GameObject.SetActive.html

    levelCompleteText.SetActive(false);

    level++;

    if (level == levelMax)
    {
        level = levelMax - 1;
        mode = GameMode.idle;

        // Reference: https://docs.unity3d.com/2021.3/Documentation/ScriptReference/GameObject.SetActive.html
        slingshot.SetActive(false);
        gameOverPanel.SetActive(true);

        return;
    }

    StartLevel();
}

    static public void SHOT_FIRED() {
        S.shotsTaken++;
    }

    static public GameObject GET_CASTLE() {
        return S.castle;
    }

    public void PlayAgain()
{
    // Reload the current scene
    // Reference: https://docs.unity3d.com/2021.3/Documentation/ScriptReference/SceneManagement.SceneManager.LoadScene.html
    SceneManager.LoadScene(SceneManager.GetActiveScene().name);
}

}