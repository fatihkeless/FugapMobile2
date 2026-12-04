using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LoadingMenu : MonoBehaviour
{

    public Image fireImage;
    public Slider fillSlider;
    public Text perText;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        fireImage.rectTransform.RotateAround(Vector3.forward, 2f * Time.deltaTime);

    }
}
