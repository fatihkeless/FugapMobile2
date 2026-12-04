using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SafeArea : MonoBehaviour
{

    [SerializeField] Canvas canvas;

    RectTransform panelsafearea;

    Rect currentsafearea = new Rect();

    ScreenOrientation currentorientation = ScreenOrientation.AutoRotation;


    // Start is called before the first frame update
    void Start()
    {
        currentorientation = Screen.orientation;
        currentsafearea = Screen.safeArea;
    }

    // Update is called once per frame
    void Update()
    {
        ApplySafeArea();
    }


    void ApplySafeArea()
    {
        if (panelsafearea == null)
            return;
        Rect safeArea = Screen.safeArea;
        Vector2 anchorMin = safeArea.position;
        Vector2 anchorMax = safeArea.position - safeArea.size;

        anchorMin.x /= canvas.pixelRect.width;
        anchorMin.y /= canvas.pixelRect.height;

        anchorMax.x /= canvas.pixelRect.width;
        anchorMax.y /= canvas.pixelRect.height;


        panelsafearea.anchorMin = anchorMin;
        panelsafearea.anchorMax = anchorMax;

        currentorientation = Screen.orientation;
        currentsafearea = Screen.safeArea;


    }

}
