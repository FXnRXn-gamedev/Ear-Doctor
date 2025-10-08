using UnityEngine;
using System.Collections;
using UnityEngine.UI;

///<summary>
///<para>Scene:All/NameOfScene/NameOfScene1,NameOfScene2,NameOfScene3...</para>
///<para>Object:N/A</para>
///<para>Description: Sample Description </para>
///</summary>

public class CharacterLock : MonoBehaviour {

	// Lock type 0 - unlocked, 1 - locked for time period, 2 - locked for video
	public int lockType;

	// Index for saving unlocked characters;
	public int lockIndex;

	public GameObject timerHolder;
	public Text timerText;

	void Start()
	{
//		switch(lockIndex)
//		{
//		case 0:
//			// If we own this character than enable him for playing
//			if (GlobalVariables.characterPrefs[0] == "djura")
//			{
////				transform.Find("CharacterImageBLACK").gameObject.SetActive(false);
////				transform.Find("UnlockTimerHolder").gameObject.SetActive(false);
////				transform.Find("LockHolder").gameObject.SetActive(false);
////				Destroy(transform.Find("CharacterImageBLACK").gameObject);
////				Destroy(transform.Find("UnlockTimerHolder").gameObject);
////				Destroy(transform.Find("LockHolder").gameObject);
////				Destroy(transform.Find("UnlockTimerHolder").gameObject);
//
//
////				transform.Find("CharacterImage").localScale = new Vector3(1f, 1f, 1f);
//				GetComponent<Animator>().Play("CharacterUnlocked", 0, 1f);
//
//				lockType = 0;
//			}
////			else
////			{
////				if (lockType == 1)
////				{
////					transform.Find("CharacterImageBLACK").gameObject.SetActive(false);
////					transform.Find("UnlockTimerHolder").gameObject.SetActive(false);
////					transform.Find("LockHolder").gameObject.SetActive(false);
////				}
////			}
//			break;
//		case 1:
//			if (GlobalVariables.characterPrefs[1] == "gazman")
//			{
////				transform.Find("CharacterImageBLACK").gameObject.SetActive(false);
////				transform.Find("UnlockTimerHolder").gameObject.SetActive(false);
////				transform.Find("LockHolder").gameObject.SetActive(false);
//				GetComponent<Animator>().Play("CharacterUnlocked", 0, 1f);
//				lockType = 0;
//			}
//			break;
//		case 2:
//			if (GlobalVariables.characterPrefs[2] == "bekrim")
//			{
////				transform.Find("CharacterImageBLACK").gameObject.SetActive(false);
////				transform.Find("UnlockTimerHolder").gameObject.SetActive(false);
////				transform.Find("LockHolder").gameObject.SetActive(false);
//				GetComponent<Animator>().Play("CharacterUnlocked", 0, 1f);
//				lockType = 0;
//			}
//			break;
//		case 3:
//			if (GlobalVariables.characterPrefs[3] == "ramizaj")
//			{
////				transform.Find("CharacterImageBLACK").gameObject.SetActive(false);
////				transform.Find("UnlockTimerHolder").gameObject.SetActive(false);
////				transform.Find("LockHolder").gameObject.SetActive(false);
//				GetComponent<Animator>().Play("CharacterUnlocked", 0, 1f);
//				lockType = 0;
//			}
//			break;
//		default:
//			break;
//		}
	}

	public void UnlockCharacter()
	{
		if (lockType == 2)
		{
			transform.Find("LockImage").gameObject.SetActive(false);
			lockType = 0;
		}

		if (lockType == 1)
		{
			lockType = 0;
			transform.Find("LockImage").gameObject.SetActive(false);
		}
	}

	public void CharacterClicked()
	{
		if (lockType == 2)
		{
			//AdsManager.Instance.IsVideoRewardAvailable();
		}

		if (lockType == 1)
		{
			// Ovde prikazati neki popup gde ce pisati da treba da se saceka jos odredjeno vreme za otkljucavanje ovog karaktera.
		}
	}
}
