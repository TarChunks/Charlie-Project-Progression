using JetBrains.Annotations;
using System;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PlayerMovement : MonoBehaviour
{
    Rigidbody playerrb;
    public float playerSpeed = 1.0f;
    float xPos;
    float yPos;
    float zPos;
    bool vertMovement = false;
    bool horzMovement = false;
    float xforce = 0.0f;
    float zforce = 0.0f;

    //Lighting
    //public Shader Shader1;
    //public Shader Shader2;
    //public Shader Shader3;
    //public Shader Shader4;
    public Material Material1;
    //public Material Material2;
    public Material Material3;
    public Material Material4;
    public Material Material5;
    [SerializeField] string shaderToggle1x1Name = "_ToggleSmooth";
    [SerializeField] string shaderToggle1x2Name = "_ToggleMetal";
    //[SerializeField] string shaderToggle2x1Name = "_BaseColor";
    [SerializeField] string shaderToggle3x1Name = "_ShininessToggle";
    [SerializeField] string shaderToggle3x2Name = "_SmoothnessToggle";
    [SerializeField] string shaderToggle4x1Name = "_EmissionToggle";

    public float boolTemp1;
    public float boolTemp2;
    public float boolTemp3;
    public float boolTemp4;

    public GameObject LoseScreen;
    public GameObject WinScreen;

    public bool isShield = false;
    public GameObject shieldObj;
    float gracePeriodTimer;
    public float gracePeriodTime = 2.0f;

    //Texture Toggles
    public Material MaterialT1;
    public Material MaterialT2;
    public Material MaterialT3;
    public Material MaterialT4;

    [SerializeField] string shaderToggle1xTName = "_TextureToggle";
    [SerializeField] string shaderToggle2xTName = "_TextureToggle";
    [SerializeField] string shaderToggle3xTName = "_TextureToggle";

    //Particle system
    public GameObject shieldParticles;
    
    //Game Design Exclusives
    bool isOver = false;
    public bool winCon = false;
    public TMP_Text score;
    public TMP_Text wintext;
    public TMP_Text losetext;
    public PlayerCollision playcol;

    //sets position of x-zpos to the current position of the object
    void Start()
    {
        shieldParticles.SetActive(false);
        playerrb = GetComponent<Rigidbody>();
        xPos = transform.position.x;
        yPos = transform.position.y;
        zPos = transform.position.z;
        MaterialT1.SetFloat("_TextureToggle", 1.0f);
        MaterialT2.SetFloat("_TextureToggle", 1.0f);
        MaterialT3.SetFloat("_TextureToggle", 1.0f);
        MaterialT4.SetFloat("_TextureToggle", 1.0f);

        isOver = false;
    }

    //checks if keys are held
    void Update()
    {
        gracePeriodTimer += Time.deltaTime;
        if (gracePeriodTimer >= gracePeriodTime && shieldParticles.activeInHierarchy == true)
        {
            shieldParticles.SetActive(false);
        }

        if (Keyboard.current.dKey.isPressed)
        {
            xforce = playerSpeed;
        }

        if (Keyboard.current.aKey.isPressed)
        {
            xforce = -playerSpeed;
        }

        if (Keyboard.current.wKey.isPressed)
        {
            zforce = playerSpeed;
        }

        if (Keyboard.current.sKey.isPressed)
        {
            zforce = -playerSpeed;
        }

        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            float shaderValue1 = Material1.GetFloat(shaderToggle1x1Name);
            float shaderValue2 = Material1.GetFloat(shaderToggle1x2Name);
            boolTemp1 = Toggle(shaderValue1);
            boolTemp2 = Toggle(shaderValue2);
            Material1.SetFloat("_ToggleSmooth", boolTemp1);
            Material1.SetFloat("_ToggleMetal", boolTemp2);

        }

        //if (Keyboard.current.digit2Key.wasPressedThisFrame)
        //{

        //    float shaderValue1 = Material2.GetFloat(shaderToggle2x1Name);
        //    boolTemp1 = Toggle(shaderValue1);
        //    Material2.SetFloat("_BaseBool", boolTemp1);
        //}

        if (Keyboard.current.digit3Key.wasPressedThisFrame)
        {
            float shaderValue1 = Material3.GetFloat(shaderToggle3x1Name);
            float shaderValue2 = Material3.GetFloat(shaderToggle3x2Name);
            boolTemp1 = Toggle(shaderValue1);
            boolTemp2 = Toggle(shaderValue2);
            Material3.SetFloat("_ShininessToggle", boolTemp1);
            Material3.SetFloat("_SmoothnessToggle", boolTemp2);
        }

        if (Keyboard.current.digit4Key.wasPressedThisFrame)
        {
            float shaderValue1 = Material4.GetFloat(shaderToggle4x1Name);
            float shaderValue2 = Material5.GetFloat(shaderToggle4x1Name);
            boolTemp1 = Toggle(shaderValue1);
            boolTemp2 = Toggle(shaderValue2);
            Material4.SetFloat("_EmissionToggle", boolTemp1);
            Material5.SetFloat("_EmissionToggle", boolTemp2);
        }


        if (Keyboard.current.tKey.wasPressedThisFrame)
        {
            float shaderValue1 = MaterialT1.GetFloat(shaderToggle1xTName);
            float shaderValue2 = MaterialT2.GetFloat(shaderToggle1xTName);
            float shaderValue3 = MaterialT3.GetFloat(shaderToggle2xTName);
            float shaderValue4 = MaterialT4.GetFloat(shaderToggle3xTName);
            boolTemp1 = Toggle(shaderValue1);
            boolTemp2 = Toggle(shaderValue2);
            boolTemp3 = Toggle(shaderValue3);
            boolTemp4 = Toggle(shaderValue4);
            MaterialT1.SetFloat("_TextureToggle", boolTemp1);
            MaterialT2.SetFloat("_TextureToggle", boolTemp2);
            MaterialT3.SetFloat("_TextureToggle", boolTemp3);
            MaterialT4.SetFloat("_TextureToggle", boolTemp4);
        }
        //Game Design Exclusives

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isOver == true)
        {
            Time.timeScale = 1.0f;
            Debug.Log("Space read " + isOver);
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            isOver = false;
        }

        //Debug.Log("Fully Updated");
    }

    //applies the final force
    void FixedUpdate()
    {
        playerrb.AddForce(new Vector3(xforce, 0, zforce), ForceMode.Force);
        xforce = 0.0f;
        zforce = 0.0f;
    }

    public void PlayerShield()
    {
        if (isShield == false)
        {
            isShield = true;
            shieldObj.SetActive(true);
        }
    }

    public void PlayerDie()
    {
        if (isShield == true && gracePeriodTimer >= gracePeriodTime)
        {
            isShield = false;
            shieldObj.SetActive(false);
            shieldParticles.SetActive(true);
            gracePeriodTimer = 0.0f;
            Debug.Log("Hit Shield");
        }
        else if (isShield == false && gracePeriodTimer >= gracePeriodTime)
        {
            if (winCon == false)
            {
                gameObject.GetComponent<MeshRenderer>().enabled = false;
                LoseScreen.SetActive(true);
                losetext.text = "GAME OVER\n\nfinal score: \n" + playcol.coinWinCount;
            }

            else if (winCon == true)
            {
                WinScreen.SetActive(true);
                wintext.text = "You Won!\n\nfinal score: \n" + playcol.coinWinCount;
            }
            score.gameObject.SetActive(false);
                isOver = true;
            Debug.Log("Now over " + isOver);
            Time.timeScale = 0.0f;
        }
    }

    //public void PlayerWin()
    //{
    //    WinScreen.SetActive(true);
    //    isOver = true;
    //    Debug.Log("Won " + isOver);
    //    Time.timeScale = 0.0f;
    //}

    public float Toggle(float toggle)
    {
        if (toggle == 0.0f)
        {
            toggle = 1.0f;
            return (toggle);
        }

        else
        {
            toggle = 0.0f;
            return (toggle);
        }
    }
}
