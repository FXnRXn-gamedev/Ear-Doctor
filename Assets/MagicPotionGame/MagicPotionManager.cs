using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;

public class MagicPotionManager : MonoBehaviour {

	public GameObject[] missionItems;

	// Potions indices and sprite images position must match
	public Sprite[] allPotions;

	// Used for starting the game (ItemDragAwake must be called)
	public GameObject[] potionObjects;

	public List<int> indices;
	public List<int> usedIndices;

	public float potionsDraggingSpeed;
	public float potionsReturningSpeed;

	public bool firstTimeStarted = false;

	public bool pouringSequenceStarted;

	public Image liquidImage1;
	public Image liquidImage2;
	public Image liquidImage3;

	public GameObject liquidParticle;
	
	public GameObject puffParticleHolder;

	public GameObject potionPouringPosition;

	private bool gameStarted = false;

	public GameObject closeButton;

	public HoldItemOverItem item;

	public GameObject clickBlocker;

	public GameObject blender;

	public GameObject closeButtonFinishedAnimationHolder;

	public bool makingPotionAutomatically;

	public bool gameFinished;

	public GameObject makePotionAutomaticallyButton;

	public Image potionLockImage;
	public Sprite potionAutoUnlockedSprite;

//	public FacebookNativeAd magicPotionNativeAd;

	public static MagicPotionManager magicPotionManager;

	void OnEnable()
	{
		if (!gameStarted)
		{
			// FIXME 8 jer cemo za sada imati 8 potiona
			indices = new List<int>();
			for (int i = 0; i < 8; i++)
			{
				indices.Add(i);
			}

			usedIndices = new List<int>();

			magicPotionManager = this;

			StartGame ();
		}

//		magicPotionNativeAd.LoadAdWithDelay(0.2f);

		UnblockClicks();
	}

	public void StartGame()
	{
		StartCoroutine(StartGameCoroutine());
		//RestartMissionPotions();
	}

	IEnumerator StartGameCoroutine()
	{
		yield return new WaitForSeconds(0.1f);

		if (GlobalVariables.removeAdsOwned)
		{
			potionLockImage.sprite = potionAutoUnlockedSprite;
		}

		gameStarted = true;

		gameFinished = false;

		makingPotionAutomatically = false;

		for (int i = 0; i < potionObjects.Length; i++)
		{
			potionObjects[i].GetComponent<ItemDragScript>().ItemDragAwake();
		}

		RestartMissionPotions();
	}

	public void CheckIfPotionIsMission(int index)
	{
		bool usedAtLeastOneItem = false;

		for (int i = 0; i < missionItems.Length; i++)
		{
			if (missionItems[i].GetComponent<PotionScript>().potionIndex == index)
			{
				//missionItems[i].GetComponent<Image>().sprite = null;

				if (!missionItems[i].GetComponent<PotionScript>().potionUsed)
				{
					missionItems[i].GetComponent<PotionScript>().potionUsed = true;
					usedAtLeastOneItem = true;

					// Play used mission potion
					missionItems[i].GetComponent<Animator>().Play("MissionPotionUsed", 0, 0);

					// SoundManager.Instance.PlayBacteriaKillSound();

					CheckIfGameIsFinished();
				}
			}
		}

		if (!usedAtLeastOneItem)
			RestartMissionPotions();
		else
		{
			MagicPotionManager.magicPotionManager.pouringSequenceStarted = false;

			if (!makingPotionAutomatically)
				closeButton.GetComponent<Button>().interactable = true;
		}
	}

	public void ChangeLiquidColor(Color c)
	{
		StartCoroutine(ChangeColorCoroutine(c));
	}

	IEnumerator ChangeColorCoroutine(Color c)
	{
		yield return new WaitForSeconds(0.2f);

		float timer = 0f;

		while (timer < 1.4f)
		{
			liquidImage1.color = Color.Lerp(liquidImage1.color, c, 2f * Time.deltaTime);
			liquidImage2.color = Color.Lerp(liquidImage3.color, c, 2f * Time.deltaTime);
			liquidImage3.color = Color.Lerp(liquidImage3.color, c, 2f * Time.deltaTime);
			liquidParticle.GetComponent<ParticleSystem>().startColor = c;
			puffParticleHolder.GetComponent<ParticleSystem>().startColor = c;
			yield return new WaitForSeconds(0.02f);
			timer += 0.02f;
		}
	}

//	public void RemoveUsedItemFromMissionItems(int index)
//	{
//		for (int i = 0; i < missionItems.Length; i++)
//		{
//			if (missionItems[i].GetComponent<PotionScript>().potionIndex == in)
//		}
//	}

	public void CheckIfGameIsFinished()
	{
		gameFinished = true;

		for (int i = 0; i < missionItems.Length; i++)
		{
			if (!missionItems[i].GetComponent<PotionScript>().potionUsed)
				gameFinished = false;
		}

		if (gameFinished)
			GameCompleted();
	}

	public void RestartMissionPotions()
	{
		StartCoroutine (RestartMissionCoroutine());
	}

	IEnumerator RestartMissionCoroutine()
	{
		if (firstTimeStarted)
		{
			// closeButton.GetComponent<Button>().interactable = false;

			// Set this flag so we cant start automatic pouring if mission is restarting
			makingPotionAutomatically = true;

			yield return new WaitForSeconds(0.7f);

			// Play puff particle
			puffParticleHolder.GetComponent<ParticleSystem>().Play ();

			SoundManager.PlaySound("WrongFruitBlenderedSound");

			yield return new WaitForSeconds(1.2f);

			missionItems[0].transform.parent.GetComponent<Animator>().Play ("SwapMissionPotions", 0, 0);
			
			yield return new WaitForSeconds(0.34f);
			
			indices.AddRange(usedIndices);
			usedIndices.Clear();
			
			for (int i = 0; i < missionItems.Length; i++)
			{
				int r = Random.Range(0, indices.Count);
				
				missionItems[i].GetComponent<Image>().sprite = allPotions[indices[r]];
				missionItems[i].GetComponent<PotionScript>().potionIndex = indices[r];
				missionItems[i].GetComponent<PotionScript>().potionUsed = false;
				missionItems[i].GetComponent<Animator>().Play("MissionPotionIdle", 0, 0);
				usedIndices.Add(indices[r]);
				indices.RemoveAt(r);
			}

			MagicPotionManager.magicPotionManager.pouringSequenceStarted = false;

			closeButton.GetComponent<Button>().interactable = true;

			makingPotionAutomatically = false;
		}
		else
		{
			firstTimeStarted = true;

			indices.AddRange(usedIndices);
			usedIndices.Clear();
			
			for (int i = 0; i < missionItems.Length; i++)
			{
				int r = Random.Range(0, indices.Count);
				
				missionItems[i].GetComponent<Image>().sprite = allPotions[indices[r]];
				missionItems[i].GetComponent<PotionScript>().potionIndex = indices[r];
				missionItems[i].GetComponent<PotionScript>().potionUsed = false;
				missionItems[i].GetComponent<Animator>().Play("MissionPotionIdle", 0, 0);
				usedIndices.Add(indices[r]);
				indices.RemoveAt(r);
			}
		}

		pouringSequenceStarted = false;
	}

	public void GameCompleted()
	{
		StartCoroutine(GameCompletedCoroutine());
	}
	
	IEnumerator GameCompletedCoroutine()
	{
		//SoundManager.Instance.PlaySuccessParticleSound();

		// PLay success particle
		LevelManager.levelManager.successParticleHolder.GetComponent<ParticleSystem>().Play();

		makePotionAutomaticallyButton.transform.parent.parent.gameObject.SetActive(false);

		// int itemIndex = item.targetItems.IndexOf(item.activeGameobject);

		// item.itemsDone[itemIndex] = true;

		// item.activeGameobject.GetComponent<BoxCollider2D>().enabled = false;
//		liquidImage1.transform.GetChild(0).GetComponent<BoxCollider2D>().enabled = false;
//		liquidImage2.transform.GetChild(0).GetComponent<BoxCollider2D>().enabled = false;
//		liquidImage3.transform.GetChild(0).GetComponent<BoxCollider2D>().enabled = false;
		blender.GetComponent<BoxCollider2D>().enabled = false;

		// Check if this phase is completed
		//if (item.CheckIfAllItemsAreFinished())
		//{
			// LevelManager.levelManager.phaseQuestsCompleted[LevelManager.levelManager.currentPhase]++;

			//item.tutorialCheckImageObjectHolder.transform.GetChild(0).GetComponent<Animator>().Play("CheckIconFinished", 0, 0);

			//item.finishedUsingItemMarkHolder.GetComponent<Animator>().Play("ItemDoneAnimation", 0, 0);

			//			if (LevelManager.levelManager.CheckIfPhaseIsFinished())
			//			{
			//				LevelManager.levelManager.successParticleHolder.particleSystem.Play();
			//			}
		//}

		// Set item graphics for item
		if (item.GetComponent<ClickItem>() != null)
			item.GetComponent<ClickItem>().SwapGraphicsWhenMiniGameIsCompleted();

		GetComponent<ItemGame>().GameFinished();

		// Show particles aroud close button;
		closeButtonFinishedAnimationHolder.SetActive(true);
		closeButton.GetComponent<Button>().interactable = true;

		yield return new WaitForSeconds(1.5f);

		//LevelManager.levelManager.transitionAnimationHolder.GetComponent<Animator>().Play("TransitionAnimation", 0 , 0);

//		yield return new WaitForSeconds(0.45f);

		// FIXME za sada cu i da zatvorim prozor u koliko korisnik ne uradi to
//		GameObject.Find("Canvas").GetComponent<MenuManager>().ClosePopUpMenu(gameObject);

		// craneObject.GetComponent<CraneControlls>().StopAllCoroutines();
		Debug.Log("Game finished!");
		
		// FIXME za sada nakon pola sekunde neka otvori opet doctor menu i da pozove sledecu igru
		// Finished crane game
		//LevelManager.levelManager.menuManager.ShowMenu(LevelManager.levelManager.doctorMenu);
		//LevelManager.levelManager.FinishedUsingItem();
	}

	public void OnMiniGameClosed()
	{
		// Set buttons and enable interaction
		item.GetComponent<HoldItemOverItem>().buttonsHolder.SetActive(true);
	}

	public void BlockClicks()
	{
		clickBlocker.SetActive(true);
	}

	public void UnblockClicks()
	{
		clickBlocker.SetActive(false);
	}

	public void WatchVideoForAutomaticalyCreatePotion()
	{
		if (!GlobalVariables.removeAdsOwned)
		{
			GlobalVariables.watchingVideoForPotion = true;
			//AdsManager.Instance.IsVideoRewardAvailable();
		}
		else
		{
			VideoWatchedRewardPlayer();
		}
	}

	public void VideoWatchedRewardPlayer()
	{
//		GameCompleted();
		MakePotionAutomatically();
	}

	public void MakePotionAutomatically()
	{
		makePotionAutomaticallyButton.SetActive(false);
		StartCoroutine(MakePotionAutomaticallyCoroutine());
	}

	public bool CheckIfAtLeastOnePotionIsPouring()
	{
		for (int i = 0; i < potionObjects.Length; i++)
			if (potionObjects[i].GetComponent<PotionScript>().pouring)
				return false;

		return true;
	}

	public IEnumerator MakePotionAutomaticallyCoroutine()
	{
		if (!gameFinished && !makingPotionAutomatically && CheckIfAtLeastOnePotionIsPouring())
		{
			closeButton.GetComponent<Button>().interactable = false;

			makingPotionAutomatically = true;

			// First potion
			if (!missionItems[0].GetComponent<PotionScript>().potionUsed)
			{
				potionObjects[missionItems[0].GetComponent<PotionScript>().potionIndex].GetComponent<ItemDragScript>().draggingSpeed = MagicPotionManager.magicPotionManager.potionsDraggingSpeed;
				potionObjects[missionItems[0].GetComponent<PotionScript>().potionIndex].GetComponent<PotionScript>().holdingThisPotion = true;
				potionObjects[missionItems[0].GetComponent<PotionScript>().potionIndex].GetComponent<ItemDragScript>().returningToStartPosition = false;
				potionObjects[missionItems[0].GetComponent<PotionScript>().potionIndex].GetComponent<BoxCollider2D>().enabled = true;

	//			potionObjects[missionItems[0].GetComponent<PotionScript>().potionIndex].GetComponent<PotionScript>().pouring = true;
	//			potionObjects[missionItems[0].GetComponent<PotionScript>().potionIndex].GetComponent<ItemDragScript>().draggingSpeed = 0;
	//			potionObjects[missionItems[0].GetComponent<PotionScript>().potionIndex].GetComponent<BoxCollider2D>().enabled = false;
				potionObjects[missionItems[0].GetComponent<PotionScript>().potionIndex].GetComponent<PotionScript>().GoToPouringPositionAndPour();

				yield return new WaitForSeconds(2f);
			}

			// Second potion
			if (!missionItems[1].GetComponent<PotionScript>().potionUsed)
			{
				potionObjects[missionItems[1].GetComponent<PotionScript>().potionIndex].GetComponent<ItemDragScript>().draggingSpeed = MagicPotionManager.magicPotionManager.potionsDraggingSpeed;
				potionObjects[missionItems[1].GetComponent<PotionScript>().potionIndex].GetComponent<PotionScript>().holdingThisPotion = true;
				potionObjects[missionItems[1].GetComponent<PotionScript>().potionIndex].GetComponent<ItemDragScript>().returningToStartPosition = false;
				potionObjects[missionItems[1].GetComponent<PotionScript>().potionIndex].GetComponent<BoxCollider2D>().enabled = true;

	//			potionObjects[missionItems[1].GetComponent<PotionScript>().potionIndex].GetComponent<PotionScript>().pouring = true;
	//			potionObjects[missionItems[1].GetComponent<PotionScript>().potionIndex].GetComponent<ItemDragScript>().draggingSpeed = 0;
	//			potionObjects[missionItems[1].GetComponent<PotionScript>().potionIndex].GetComponent<BoxCollider2D>().enabled = false;
				potionObjects[missionItems[1].GetComponent<PotionScript>().potionIndex].GetComponent<PotionScript>().GoToPouringPositionAndPour();

				yield return new WaitForSeconds(2f);
			}

			// Third potion
			if (!missionItems[2].GetComponent<PotionScript>().potionUsed)
			{
				potionObjects[missionItems[2].GetComponent<PotionScript>().potionIndex].GetComponent<ItemDragScript>().draggingSpeed = MagicPotionManager.magicPotionManager.potionsDraggingSpeed;
				potionObjects[missionItems[2].GetComponent<PotionScript>().potionIndex].GetComponent<PotionScript>().holdingThisPotion = true;
				potionObjects[missionItems[2].GetComponent<PotionScript>().potionIndex].GetComponent<ItemDragScript>().returningToStartPosition = false;
				potionObjects[missionItems[2].GetComponent<PotionScript>().potionIndex].GetComponent<BoxCollider2D>().enabled = true;

	//			potionObjects[missionItems[2].GetComponent<PotionScript>().potionIndex].GetComponent<PotionScript>().pouring = true;
	//			potionObjects[missionItems[2].GetComponent<PotionScript>().potionIndex].GetComponent<ItemDragScript>().draggingSpeed = 0;
	//			potionObjects[missionItems[2].GetComponent<PotionScript>().potionIndex].GetComponent<BoxCollider2D>().enabled = false;
				potionObjects[missionItems[2].GetComponent<PotionScript>().potionIndex].GetComponent<PotionScript>().GoToPouringPositionAndPour();
			}
		}
	}
}
