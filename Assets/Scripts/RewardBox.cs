using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RewardBox : MonoBehaviour
{

    private Animator animBox;
     bool boxIdleFinish;
    private BoxCollider boxboxCollider;
    float timer;
    private AddRewards _addRewards;

    private void Awake()
    {
        if(PlayerPrefs.GetInt("CurrentSceneIndex") % 20 < 4)
        {
            Destroy(gameObject);
        }
        else
        {
            gameObject.SetActive(false);
        }
        _addRewards = GameObject.FindGameObjectWithTag("AddMob").GetComponent<AddRewards>();
        boxIdleFinish = false;
        animBox = GetComponent<Animator>();
        boxboxCollider = GetComponent<BoxCollider>();

    }
    // Start is called before the first frame update
    void Start()
    {
        timer = 5f;
    }

    // Update is called once per frame
    void Update()
    {
        if (!boxIdleFinish && animBox.GetCurrentAnimatorStateInfo(0).normalizedTime >= 0.9842703f)
        {
            boxboxCollider.enabled = true;
            boxIdleFinish = true;
        }
        timer -= Time.deltaTime;
        if(timer <= 0)
        {
            Destroy(gameObject);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ball"))
        {
            animBox.Play("Open");
            boxboxCollider.enabled = false;
            Destroy(collision.gameObject);
            StartCoroutine(destroyDelay());
        }
    }

    IEnumerator destroyDelay()
    {
        yield return new WaitForSeconds(1);
        _addRewards.ShowRewardedAdPrivateBall();
        Destroy(gameObject);
    }

}
