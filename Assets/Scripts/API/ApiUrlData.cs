using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ApiData", menuName = "ScriptableObjects/Create ApiData", order = 1)]
public class ApiUrlData : ScriptableObject
{
    #region UserBlockchainInfo
    // post
    protected string userBlockchainInfoCreate = "http://146.190.115.225:8080/userBlockchainInfo/add";
    internal string UserBlockchainInfoCreate { get => userBlockchainInfoCreate; }

    protected string getAllBlockchainInfo = "http://146.190.115.225:8080/userBlockchainInfo/all";
    internal string GetAllBlockchainInfo { get => getAllBlockchainInfo; }

    /* 

   ```json
	[{
		"id": 1,
		"userId": "1",
		"contractId": "xxx3434612",
		"contractAddress": "/xxx3434612_QCFGH",
		"amount": 123
	}]

    */


    //get
    protected string getBlockchainInfoWithUserId = "http://146.190.115.225:8080/userBlockchainInfo/{userId}";
    internal string GetBlockchainInfoWithUserId { get => getBlockchainInfoWithUserId; }



    /*
     
     ```json
	{
		"id": 1,
		"userId": "1",
		"contractId": "xxx3434612",
		"contractAddress": "/xxx3434612_QCFGH",
		"amount": 123
	}
     
     */

    #endregion


    #region UserBoostInfo
    //post
    protected string userBoostInfoCreate = "http://146.190.115.225:8080/userBoost/add";
    internal string UserBoostInfoCreate { get => userBoostInfoCreate; }

    /*
     ```json
	{
	"userId" :"1",
	"time" : "2023-08-25-08 09:13:30",
	"boostStatus" : "Active",
	"activationTime" : "2023-08-25-08 09:00:00",
	"userScore" : "352",
	"tokenCount" : "5"
	}
     */



    //get
    protected string getAllUserBoostList = "http://146.190.115.225:8080/userBoost/all";
    internal string GetAllUserBoostList { get => getAllUserBoostList; }

    /*
     
	Response
	```json
	[{
	"id": 1,
	"userId": "1",
	"time": "2023-08-25-08 09:13:30",
	"boostStatus": "Active",
	"activationTime": "2023-08-25-08 09:00:00",
	"userScore": "352",
	"tokenCount": "5"
	}]

     */



    //get
    protected string getUserBoostInfoWithUserId = "http://146.190.115.225:8080/userBoost/{userId}";
    internal string GetUserBoostInfoWithUserId { get => getUserBoostInfoWithUserId; }


    /*
     * 
     {
	"id": 1,
	"userId": "1",
	"time": "2023-08-25-08 09:13:30",
	"boostStatus": "Active",
	"activationTime": "2023-08-25-08 09:00:00",
	"userScore": "352",
	"tokenCount": "5"
	}

     */



    #endregion

    #region UserScore

    //post
    protected string userScoreCreate = "http://146.190.115.225:8080/userScore/add";
    internal string UserScoreCreate { get => userScoreCreate; }

    /*
     {
	"userId" :"1",
	"currentTime" : "2023-08-25-08 09:13:30",
	"score" : 324
	}
    */


    // get
    protected string getAllUserScoreList = "http://146.190.115.225:8080/userScore/all";
    internal string GetAllUserScoreList { get => getAllUserScoreList; }

    /*
     {
	"userId" :"1",
	"currentTime" : "2023-08-25-08 09:13:30",
	"score" : 324
	}
    */


    // get
    protected string getUserScoreInfoWithUserId = "http://146.190.115.225:8080/userScore/3";
    internal string GetUserScoreInfoWithUserId { get => getUserScoreInfoWithUserId; }


    /*
    {
   "userId" :"1",
   "currentTime" : "2023-08-25-08 09:13:30",
   "score" : 324
   }
   */

    //get
    protected string getScoreGreater = "http://146.190.115.225:8080/userScore/greater/{score}";
    internal string GetScoreGreater { get => getScoreGreater; }

    /*
    {
   "userId" :"1",
   "currentTime" : "2023-08-25-08 09:13:30",
   "score" : 324
   }
   */


    //get
    protected string getScoreLess = "http://146.190.115.225:8080/userScore/less/{score}";
    internal string GetScoreLess { get => getScoreLess; }



    // null


    #endregion

    #region User
    // post
    protected string userCreate = "http://146.190.115.225:8080/user/add";
    internal string UserCreate { get => userCreate; }



    // get
    protected string getAllUserList = "http://146.190.115.225:8080/user/all";
    internal string GetAllUserList { get => getAllUserList; }

    /* [{
    "id": 14,
    "accountInfo": null,
    "firstName": null,
    "lastName": null,
    "userName": "aas#8553",
    "email": null,
    "deleted": null,
    "accountStatus": null,
    "password": null,
    "mobilePhone": null,
    "systemTime": null,
    "deviceId": null,
    "walletId": null,
    "tokenCount": null,
    "activeTokenCount": null,
    "passiveTokenCount": null,
    "location": null,
    "activeAmount": null,
    "prefCode": null
  }] */



    // get +email
    protected string getUserWithEmail = "http://146.190.115.225:8080/user/byEmail?email=";
    internal string GetUserWithEmail { get => getUserWithEmail; }


    // get 

    protected string getUserWithUserName = "http://146.190.115.225:8080/user/byUserName?userNAme=";
    internal string GetUserWithUsername { get => getUserWithUserName; }


    protected string getUserLoginService = "http://146.190.115.225:8080/user/loginService?";

    internal string GetUserLoginService { get => getUserLoginService; }



    #endregion


}
