using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BarAnim : MonoBehaviour
{



    public BarAnim otherBar;

    public Vector2 animPos;

    public Vector2 startPos;

    public bool animBool;

    private RectTransform rectTransform;

    [Range(0, 10)] public float animSpeed;


    public Animator animatorBar;

    private void Start()
    {

        animatorBar = GetComponent<Animator>();

        rectTransform = GetComponent<RectTransform>();

        startPos = rectTransform.position;

        animBool = false;

        transform.GetChild(0).gameObject.GetComponent<Button>().onClick.AddListener(animBoolFunc);
        
    }

    private void Update()
    {


            


    }
    public void animBoolFunc()
    {

        if (!animBool)
        {
            animBool = true;
            animatorBar.SetBool("AnimBool", true);
            
            if (otherBar.animBool)
            {
                otherBar.animBool = false;
                otherBar.animatorBar.SetBool("AnimBool", false);
            }
        }

        else
        {
            animBool = false;
            animatorBar.SetBool("AnimBool", false);

        }



    }

    internal void animFunc(bool newBool)
    {
        if (newBool)
        {
            rectTransform.position = Vector2.Lerp(startPos, animPos, Time.deltaTime * animSpeed);
        }
        else
        {
            rectTransform.position = Vector2.Lerp(animPos, startPos, Time.deltaTime * animSpeed);
        }
        
    }

}
