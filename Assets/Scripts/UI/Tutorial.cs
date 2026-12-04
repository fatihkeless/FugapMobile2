using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Tutorial : MonoBehaviour
{

    [SerializeField] protected bool firstPlay;
    [SerializeField] GameObject TutorialObj;


    // Start is called before the first frame update
    void Start()
    {
        if (!firstPlay )    
        {
            TutorialObj.SetActive(true);
            firstPlay = true;
            
        }
        else
        {
            TutorialObj.SetActive(false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
