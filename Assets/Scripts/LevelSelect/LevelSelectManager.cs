using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;

///<summary>
///<para>Scene:All/NameOfScene/NameOfScene1,NameOfScene2,NameOfScene3...</para>
///<para>Object:N/A</para>
///<para>Description: Sample Description </para>
///</summary>

public class LevelSelectManager : MonoBehaviour {

	public List<GameObject> listOfLevels;

	public GameObject scrollRectHolder;

	public Vector3[] characterPositions;

	public GameObject homeButton;
	public GameObject soundButton;

	public GameObject currentLevelParticle;

	public GameObject[] particles;

	public MenuManager menuManager;

	public static LevelSelectManager lsm;

	void Awake()
	{
		// Set character locks
		CheckLevels();

		if (GlobalVariables.removeAdsOwned)
		{
			homeButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(homeButton.GetComponent<RectTransform>().anchoredPosition.x, -100f);
			soundButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(soundButton.GetComponent<RectTransform>().anchoredPosition.x, -100f);
		}

		lsm = this;
	}

	void CheckLevels()
	{
		listOfLevels[0].transform.parent.Find("LockImage").GetComponent<Image>().enabled = false;
		listOfLevels[1].transform.parent.Find("LockImage").GetComponent<Image>().enabled = false;
		listOfLevels[0].transform.parent.Find("LockImage/Klapa").GetComponent<Image>().enabled = false;
		listOfLevels[1].transform.parent.Find("LockImage/Klapa").GetComponent<Image>().enabled = false;

		if ((GlobalVariables.characterLocks[2] == "sugi"/* && 1 != GlobalVariables.lastUnlockedCharacterIndex*/) || GlobalVariables.allLevelsOwned || PlayerPrefs.GetString("svinivoi") == "jeste")
		{
			listOfLevels[2].transform.parent.Find("LockImage").GetComponent<Image>().enabled = false;
			listOfLevels[2].transform.parent.Find("LockImage/Klapa").GetComponent<Image>().enabled = false;
		}

		if ((GlobalVariables.characterLocks[3] == "bugi"/* && 2 != GlobalVariables.lastUnlockedCharacterIndex*/) || GlobalVariables.allLevelsOwned || PlayerPrefs.GetString("svinivoi") == "jeste")
		{
			listOfLevels[3].transform.parent.Find("LockImage").GetComponent<Image>().enabled = false;
			listOfLevels[3].transform.parent.Find("LockImage/Klapa").GetComponent<Image>().enabled = false;
		}

		if ((GlobalVariables.characterLocks[4] == "botko"/* && 3 != GlobalVariables.lastUnlockedCharacterIndex*/) || GlobalVariables.allLevelsOwned || PlayerPrefs.GetString("svinivoi") == "jeste")
		{
			listOfLevels[4].transform.parent.Find("LockImage").GetComponent<Image>().enabled = false;
			listOfLevels[4].transform.parent.Find("LockImage/Klapa").GetComponent<Image>().enabled = false;
		}

		if ((GlobalVariables.characterLocks[5] == "smotko"/* && 4 != GlobalVariables.lastUnlockedCharacterIndex*/) || GlobalVariables.allLevelsOwned || PlayerPrefs.GetString("svinivoi") == "jeste")
		{
			listOfLevels[5].transform.parent.Find("LockImage").GetComponent<Image>().enabled = false;
			listOfLevels[5].transform.parent.Find("LockImage/Klapa").GetComponent<Image>().enabled = false;
		}

		if ((GlobalVariables.characterLocks[6] == "tatko"/* && 5 != GlobalVariables.lastUnlockedCharacterIndex*/) || GlobalVariables.allLevelsOwned || PlayerPrefs.GetString("svinivoi") == "jeste")
		{
			listOfLevels[6].transform.parent.Find("LockImage").GetComponent<Image>().enabled = false;
			listOfLevels[6].transform.parent.Find("LockImage/Klapa").GetComponent<Image>().enabled = false;
		}

//		if ((GlobalVariables.characterLocks[7] == "ratko"/* && 6 != GlobalVariables.lastUnlockedCharacterIndex*/) || GlobalVariables.allLevelsOwned)
//			listOfLevels[7].transform.parent.Find("LockImage").GetComponent<Image>().enabled = false;
//
//		if ((GlobalVariables.characterLocks[7] == "bulatko" && 7 != GlobalVariables.lastUnlockedCharacterIndex) || GlobalVariables.allLevelsOwned)
//			listOfLevels[7].transform.Find("LockImage").GetComponent<Image>().enabled = false;
//
//		if ((GlobalVariables.characterLocks[8] == "bekrim" && 8 != GlobalVariables.lastUnlockedCharacterIndex) || GlobalVariables.allLevelsOwned)
//			listOfLevels[8].transform.Find("LockImage").GetComponent<Image>().enabled = false;
//
//		if ((GlobalVariables.characterLocks[9] == "gazmen" && 9 != GlobalVariables.lastUnlockedCharacterIndex) || GlobalVariables.allLevelsOwned)
//			listOfLevels[9].transform.Find("LockImage").GetComponent<Image>().enabled = false;
	}

//	IEnumerator UnlockNewCharacter()
//	{
//		yield return new WaitForSeconds(0.8f);
//
//		SoundManager.PlaySound("CharacterUnlockedSound");
//
//		yield return new WaitForSeconds(0.4f);
//
//		listOfLevels[GlobalVariables.lastUnlockedCharacterIndex].GetComponent<Animator>().Play("CharacterUnlocked", 0, 0);
//
//		GlobalVariables.playCharacterUnlockAnimation = false;
//
//		yield return new WaitForSeconds(1f);
//
//		GameObject.Find("Canvas").GetComponent<MenuManager>().loadingHolder.GetComponent<CanvasGroup>().blocksRaycasts = false;
//
//		listOfLevels[GlobalVariables.lastUnlockedCharacterIndex].transform.Find("LockImage").GetComponent<Image>().enabled = false;
////		listOfLevels[GlobalVariables.lastUnlockedCharacterIndex].GetComponent<Button>().enabled = true;
//	}

	public void SelectCharacter(int index)
	{
		GlobalVariables.selectedCharacterIndex = index;
		//Application.LoadLevel("Level");


		switch(index)
		{
		case 0:
			SoundManager.PlaySound("CharacterSelected");

//			GameObject.Find("Canvas").GetComponent<MenuManager>().loadingHolder.GetComponent<CanvasGroup>().blocksRaycasts = true;
			GameObject.Find("Canvas").GetComponent<GraphicRaycaster>().enabled = false;

			listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterSelected", 0, 0);

			StartCoroutine(SelectCharacterCoroutine());
			break;
		case 1:
			SoundManager.PlaySound("CharacterSelected");

//			GameObject.Find("Canvas").GetComponent<MenuManager>().loadingHolder.GetComponent<CanvasGroup>().blocksRaycasts = true;
			GameObject.Find("Canvas").GetComponent<GraphicRaycaster>().enabled = false;

			listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterSelected", 0, 0);

			StartCoroutine(SelectCharacterCoroutine());
			break;
		case 2:
			if (GlobalVariables.characterLocks[2] == "sugi" || GlobalVariables.allLevelsOwned || PlayerPrefs.GetString("svinivoi") == "jeste")
			{
				SoundManager.PlaySound("CharacterSelected");

//				GameObject.Find("Canvas").GetComponent<MenuManager>().loadingHolder.GetComponent<CanvasGroup>().blocksRaycasts = true;
				GameObject.Find("Canvas").GetComponent<GraphicRaycaster>().enabled = false;

				listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterSelected", 0, 0);

				StartCoroutine(SelectCharacterCoroutine());
			}
			else
			{
				// Try to unlock character via video
				GlobalVariables.videoCharacterIndex = 2;
				GlobalVariables.watchingVideoForCharacter = true;

				//AdsManager.Instance.IsVideoRewardAvailable();

				listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterLocked", 0, 0);
				SoundManager.PlaySound("WrongFruitBlenderedSound");
			}
			break;
		case 3:
			if (GlobalVariables.characterLocks[3] == "bugi" || GlobalVariables.allLevelsOwned || PlayerPrefs.GetString("svinivoi") == "jeste")
			{
				SoundManager.PlaySound("CharacterSelected");

//				GameObject.Find("Canvas").GetComponent<MenuManager>().loadingHolder.GetComponent<CanvasGroup>().blocksRaycasts = true;
				GameObject.Find("Canvas").GetComponent<GraphicRaycaster>().enabled = false;

				listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterSelected", 0, 0);

				StartCoroutine(SelectCharacterCoroutine());
			}
			else
			{
				// Try to unlock character via video
				GlobalVariables.videoCharacterIndex = 3;
				GlobalVariables.watchingVideoForCharacter = true;

				//AdsManager.Instance.IsVideoRewardAvailable();

				listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterLocked", 0, 0);
				SoundManager.PlaySound("WrongFruitBlenderedSound");
			}
			break;
		case 4:
			if (GlobalVariables.characterLocks[4] == "botko" || GlobalVariables.allLevelsOwned || PlayerPrefs.GetString("svinivoi") == "jeste")
			{
				SoundManager.PlaySound("CharacterSelected");

//				GameObject.Find("Canvas").GetComponent<MenuManager>().loadingHolder.GetComponent<CanvasGroup>().blocksRaycasts = true;
				GameObject.Find("Canvas").GetComponent<GraphicRaycaster>().enabled = false;

				listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterSelected", 0, 0);

				StartCoroutine(SelectCharacterCoroutine());
			}
			else
			{
				// Try to unlock character via video
				GlobalVariables.videoCharacterIndex = 4;
				GlobalVariables.watchingVideoForCharacter = true;

				//AdsManager.Instance.IsVideoRewardAvailable();

				listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterLocked", 0, 0);
				SoundManager.PlaySound("WrongFruitBlenderedSound");
			}
			break;
		case 5:
			if (GlobalVariables.characterLocks[5] == "smotko" || GlobalVariables.allLevelsOwned || PlayerPrefs.GetString("svinivoi") == "jeste")
			{
				SoundManager.PlaySound("CharacterSelected");

//				GameObject.Find("Canvas").GetComponent<MenuManager>().loadingHolder.GetComponent<CanvasGroup>().blocksRaycasts = true;
				GameObject.Find("Canvas").GetComponent<GraphicRaycaster>().enabled = false;

				listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterSelected", 0, 0);

				StartCoroutine(SelectCharacterCoroutine());
			}
			else
			{
				// Try to unlock character via video
				GlobalVariables.videoCharacterIndex = 5;
				GlobalVariables.watchingVideoForCharacter = true;

				//AdsManager.Instance.IsVideoRewardAvailable();

				listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterLocked", 0, 0);
				SoundManager.PlaySound("WrongFruitBlenderedSound");
			}
			break;
		case 6:
			if (GlobalVariables.characterLocks[6] == "tatko" || GlobalVariables.allLevelsOwned || PlayerPrefs.GetString("svinivoi") == "jeste")
			{
				SoundManager.PlaySound("CharacterSelected");

//				GameObject.Find("Canvas").GetComponent<MenuManager>().loadingHolder.GetComponent<CanvasGroup>().blocksRaycasts = true;
				GameObject.Find("Canvas").GetComponent<GraphicRaycaster>().enabled = false;

				listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterSelected", 0, 0);

				StartCoroutine(SelectCharacterCoroutine());
			}
			else
			{
				// Try to unlock character via video
				GlobalVariables.videoCharacterIndex = 6;
				GlobalVariables.watchingVideoForCharacter = true;

				//AdsManager.Instance.IsVideoRewardAvailable();

				listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterLocked", 0, 0);
				SoundManager.PlaySound("WrongFruitBlenderedSound");
			}
			break;
		case 7:
			if (GlobalVariables.characterLocks[7] == "ratko" || GlobalVariables.allLevelsOwned || PlayerPrefs.GetString("svinivoi") == "jeste")
			{
				SoundManager.PlaySound("CharacterSelected");

//				GameObject.Find("Canvas").GetComponent<MenuManager>().loadingHolder.GetComponent<CanvasGroup>().blocksRaycasts = true;
				GameObject.Find("Canvas").GetComponent<GraphicRaycaster>().enabled = false;

				listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterSelected", 0, 0);

				StartCoroutine(SelectCharacterCoroutine());
			}
			else
			{
				// Try to unlock character via video
				GlobalVariables.videoCharacterIndex = 7;
				GlobalVariables.watchingVideoForCharacter = true;

				//AdsManager.Instance.IsVideoRewardAvailable();

				listOfLevels[GlobalVariables.selectedCharacterIndex].transform.parent.GetComponent<Animator>().Play("CharacterLocked", 0, 0);
				SoundManager.PlaySound("WrongFruitBlenderedSound");
			}
			break;
		}
	}


	IEnumerator SelectCharacterCoroutine()
	{
		for (int i = 0; i < particles.Length; i++)
			particles[i].SetActive(false);

		yield return new WaitForSeconds(1.2f);

		// Find menu manager and play loading arrive animation
		GlobalVariables.playLoadingDepart = true;
		GameObject.Find("Canvas").GetComponent<MenuManager>().LoadSceneWithLoading("Level");
	}

	// Promenljive i fje za watch video
	public GameObject watchVideoPopup;

	public void ShowVideoRewardPopup()
	{
		menuManager.ShowPopUpMenu(watchVideoPopup);
	}

	public void CloseVideoRewardPopup()
	{
		menuManager.ClosePopUpMenu(watchVideoPopup);
	}

	public void ShowVideoReward()
	{
		//AdsManager.Instance.ShowVideoReward();
	}
}