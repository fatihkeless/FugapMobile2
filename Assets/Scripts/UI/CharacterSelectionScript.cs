using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CharacterSelectionScript : MonoBehaviour
{
    public GameObject[] characterList;
    public int currentCharacterIndex;

    GameManager _gameManager;
    private SoundManager _soundManager;
    public bool characterBool;
    public bool weaponBool;

    public GameObject[] weaponList;
    public int currentWeaponIndex;

    GameObject oldObj;
    public Button weaponRight;
    public Button weaponLeft;
    public Button characterRight;
    public Button characterLeft;

    private Light directionalLight;

    // Start is called before the first frame update
    private void Awake()
    {
        weaponBool = false;
        characterBool = false;
        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        _soundManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();
        directionalLight = GameObject.FindGameObjectWithTag("Light").GetComponent<Light>();
    }
    void Start()
    {
        characterRight.onClick.AddListener(_soundManager.getJoystickClip);
        characterLeft.onClick.AddListener(_soundManager.getJoystickClip);
        weaponRight.onClick.AddListener(_soundManager.getJoystickClip);
        weaponLeft.onClick.AddListener(_soundManager.getJoystickClip);
    }

    // Update is called once per frame
    void Update()
    {
        if (characterBool)
        {

            currentCharacterIndex = currentCharacterIndex % characterList.Length;


            for (int i = 0; i < characterList.Length; i++)
            {
                if (currentCharacterIndex == i)
                {
                    characterList[i].SetActive(true);
                }
                else
                {
                    characterList[i].SetActive(false);
                }
            }
        }
        else
        {
            for (int i = 0; i < characterList.Length; i++)
            {
               
                    characterList[i].SetActive(false);
                
            }
        }

        if (!weaponBool)
        {

            for (int i = 0; i < weaponList.Length; i++)
            {

                weaponList[i].SetActive(false);

            }
           
        }


        if (Input.GetKeyDown(KeyCode.Alpha8))
        {
            addListWeaponObj(weaponList[0]);
        }


        

    }

    

    public void delayWeapon()
    {
        StartCoroutine(DelayedWeaponActivation(1.67f));
    }
    private IEnumerator DelayedWeaponActivation(float delay)
    {
        for (int i = 0; i < weaponList.Length; i++)
        {
            weaponList[i].SetActive(false);
        }
        yield return new WaitForSeconds(delay);

        if (weaponBool)
        {
            currentWeaponIndex = currentWeaponIndex % weaponList.Length;

            for (int i = 0; i < weaponList.Length; i++)
            {
                weaponList[i].SetActive(i == currentWeaponIndex);
                oldObj = weaponList[i];
            }
        }
        else
        {
            for (int i = 0; i < weaponList.Length; i++)
            {
                weaponList[i].SetActive(false);
            }
        }

        yield break;
    }


    public void addIndex(int value)
    {

        int rankScore = PlayerPrefs.GetInt("Score");

        int scoreSilver = 10000;
        int scoreGold = 20000;

        float amountSilver = (float)rankScore * (1 / (float)scoreSilver);
        float amountGold = (float)rankScore * (1 / (float)scoreGold);

        if (rankScore < scoreSilver)
        {
            // sadece ilk silahAçýk
            if (currentCharacterIndex == 0)
            {
                directionalLight.enabled = false;

                characterList[1].transform.GetChild(0).GetComponent<Canvas>().enabled = true;
                characterList[1].transform.GetChild(0).transform.GetChild(1).gameObject.GetComponent<Image>().fillAmount = amountSilver;
            }
            else if (currentCharacterIndex > 0)
            {
                directionalLight.enabled = true;
            }

        }
        else if (rankScore >= scoreSilver)
        {
            // tüm silahlar açýk
            directionalLight.enabled = true;
        }

        currentCharacterIndex += value;
        if(currentCharacterIndex < 0)
        {
            currentCharacterIndex = characterList.Length - 1;
        }

        



    }
    public void addWeaponIndex(int value)
    {
        directionalLight.enabled = true;
        currentWeaponIndex += value;
        if (currentWeaponIndex < 0)
        {
            currentWeaponIndex = weaponList.Length - 1;
        }

        StartCoroutine(DelayedWeaponActivation(0.1f));

        int rankScore = PlayerPrefs.GetInt("Score");

        int scoreSilver = 10000;
        int scoreGold = 20000;

        float amountSilver = (float)rankScore * (1 / (float)scoreSilver);
        float amountGold = (float)rankScore * (1 / (float)scoreGold);


        if (rankScore < scoreSilver)
        {
            if (currentWeaponIndex != 0)
            {
                
              //  directionalLight.enabled = false;
                weaponList[1].transform.GetChild(0).GetComponent<Canvas>().enabled = true;
                weaponList[1].transform.GetChild(0).transform.GetChild(1).gameObject.GetComponent<Image>().fillAmount = amountSilver;
                weaponList[2].transform.GetChild(0).GetComponent<Canvas>().enabled = true;
                weaponList[2].transform.GetChild(0).transform.GetChild(1).gameObject.GetComponent<Image>().fillAmount = amountGold;
                weaponList[3].transform.GetChild(0).GetComponent<Canvas>().enabled = true;
                weaponList[3].transform.GetChild(0).transform.GetChild(1).gameObject.GetComponent<Image>().fillAmount = amountGold;
            }
            else 
            {
              //  directionalLight.enabled = true;
            }



        }
        else if (rankScore >= scoreSilver && rankScore < scoreGold)
        {
            if (currentWeaponIndex <= 1)
            {
              //  directionalLight.enabled = true;
            }
            else
            {
              //  directionalLight.enabled = false;
                weaponList[2].transform.GetChild(0).GetComponent<Canvas>().enabled = true;
                weaponList[2].transform.GetChild(0).transform.GetChild(1).gameObject.GetComponent<Image>().fillAmount = amountGold;
                weaponList[3].transform.GetChild(0).GetComponent<Canvas>().enabled = true;
                weaponList[3].transform.GetChild(0).transform.GetChild(1).gameObject.GetComponent<Image>().fillAmount = amountGold;
            }
        }
        else if (rankScore >= scoreGold)
        {
           // directionalLight.enabled = true;
        }
    }


    public void weaponBoolSection()
    {
        if (weaponBool)
        {

            int rankScore = PlayerPrefs.GetInt("Score");

            int scoreSilver = 10000;
            int scoreGold = 20000;

            if (rankScore < scoreSilver)
            {
                // sadece ilk silahAçýk
                if (currentWeaponIndex == 0)
                {
                    PlayerPrefs.SetInt("CurrentWeaponIndex", currentWeaponIndex);
                    Debug.Log(PlayerPrefs.GetInt("CurrentWeaponIndex"));
                }

            }
            else if (rankScore >= scoreSilver && rankScore < scoreGold)
            {
                if(currentWeaponIndex <= 1)
                {

                    PlayerPrefs.SetInt("CurrentWeaponIndex", currentWeaponIndex);
                    Debug.Log(PlayerPrefs.GetInt("CurrentWeaponIndex"));
                }
                
            }
            else if (rankScore > scoreGold)
            {

                PlayerPrefs.SetInt("CurrentWeaponIndex", currentWeaponIndex);
                Debug.Log(PlayerPrefs.GetInt("CurrentWeaponIndex"));

            }

            weaponBool = false;
            

        }
        else
        {
            int rankScore = PlayerPrefs.GetInt("Score");

            int scoreSilver = 10000;
            int scoreGold = 20000;

            if (rankScore < scoreSilver)
            {
                // sadece ilk silahAçýk
                if (currentCharacterIndex == 0)
                {
                    PlayerPrefs.SetInt("CurrentWeaponIndex", currentWeaponIndex);
                    Debug.Log(PlayerPrefs.GetInt("CurrentWeaponIndex"));
                    addListWeaponObj(weaponList[1]);
                    addListWeaponObj(weaponList[2]);
                    addListWeaponObj(weaponList[3]);
                }

            }
            else if (rankScore >= scoreSilver && rankScore < scoreGold)
            {
                if (currentWeaponIndex <= 1)
                {
                    PlayerPrefs.SetInt("CurrentWeaponIndex", currentWeaponIndex);
                    Debug.Log(PlayerPrefs.GetInt("CurrentWeaponIndex"));
                    addListWeaponObj(weaponList[2]);
                    addListWeaponObj(weaponList[3]);
                }

            }
            else if (rankScore > scoreGold)
            {
                PlayerPrefs.SetInt("CurrentWeaponIndex", currentWeaponIndex);
                Debug.Log(PlayerPrefs.GetInt("CurrentWeaponIndex"));

            }


            weaponBool = true;
            
        }
    }
    public void characterBoolSection()
    {
        if (characterBool)
        {

            int rankScore = PlayerPrefs.GetInt("Score");

            int scoreSilver = 10000;
            int scoreGold = 20000;


            if (rankScore < scoreSilver)
            {
                // sadece ilk silahAçýk
                if(currentCharacterIndex == 0)
                {
                    PlayerPrefs.SetInt("CurrentCharacterIndex", currentCharacterIndex);
                    Debug.Log(PlayerPrefs.GetInt("CurrentCharacterIndex"));
                }

            }
            else if (rankScore >= scoreSilver)
            {
                // tüm silahlar açýk
                PlayerPrefs.SetInt("CurrentCharacterIndex", currentCharacterIndex);
                Debug.Log(PlayerPrefs.GetInt("CurrentCharacterIndex"));
            }

            characterBool = false;
            
        }
        else
        {
            characterBool = true;
            int rankScore = PlayerPrefs.GetInt("Score");

            int scoreSilver = 10000;


            if (rankScore < scoreSilver)
            {
                // sadece ilk silahAçýk
                if (currentCharacterIndex == 0)
                {
                    
                    addListWeaponObj(characterList[1]);
                }

            }
            

        }
    }


    // child  daki tüm objelerde materal var
    // onlarý bir listeye alýp belli bir seviyede deðilse rendererdan material color 0000;
    //

    public void addListWeaponObj(GameObject obj)
    {


        List<Material> materialLisFunc = new List<Material>();

        Transform[] allChild = obj.GetComponentsInChildren<Transform>();


        foreach(Transform child in allChild)
        {

            Renderer newRenderer = child.gameObject.GetComponent<Renderer>();

            if(newRenderer != null)
            {

                Material newMat = newRenderer.material;

                if (!materialLisFunc.Contains(newMat))
                {
                    materialLisFunc.Add(newMat);
                }
                


            }


            


        }

        materialBlack(materialLisFunc);







    }

    public void materialBlack(List<Material> matList)
    {
        for(int i = 0; i < matList.Count; i++)
        {
            matList[i].color = new Color(0,0,0,1);
        }
    }





    


}
