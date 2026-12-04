using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIAnim : MonoBehaviour
{
    RectTransform target;
    bool destroy;
    bool move;
    private GameManager _gameManager;
    public RectTransform rectTransform;
    private SoundManager _soundManager;

    // Start is called before the first frame update
    void Start()
    {

        _gameManager = GameObject.FindGameObjectWithTag("GameManager").GetComponent<GameManager>();
        rectTransform = GetComponent<RectTransform>();
        target = _gameManager._target;
        transform.parent = _gameManager.canvasTransform;
        destroy = false;
        move = true;
        rectTransform.anchoredPosition = _gameManager.starSpawnPos.GetComponent<RectTransform>().anchoredPosition;
        _soundManager = GameObject.FindGameObjectWithTag("SoundManager").GetComponent<SoundManager>();
    }

    // Update is called once per frame
    void Update()
    {
        if (move)
        {

            float newDistance = Vector2.Distance(rectTransform.anchoredPosition, target.anchoredPosition);


            rectTransform.anchoredPosition =
            Vector2.Lerp(rectTransform.anchoredPosition
            , target.GetComponent<RectTransform>().anchoredPosition, Time.deltaTime * 4);

            if (newDistance < 5)
            {
                _soundManager.getStarCollectClip();
                move = false;
                destroy = true;
            }
        }




        if (destroy)
        {

            Destroy(gameObject);
        }


    }


    private void OnDestroy()
    {


    }
}
