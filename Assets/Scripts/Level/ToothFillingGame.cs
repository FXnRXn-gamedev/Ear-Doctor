using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class ToothFillingGame : MonoBehaviour {

	public string lastColliderName;
	public GameObject[] stars;

	public int starsCollected;

	public Animator fillingAnimationHolder;

	private bool gameWon;

	public GameObject closeButtonFinishedAnimationHolder;

	private bool isHoldingFingerDown;

	public Image holeInToothImageHolder;

	public Button closeFillingWindowButton;

	public HoldItemOverItem itemForThisGame;

	public GameObject tutorialHolder;

	void Awake()
	{
		lastColliderName = "";
		gameWon = false;
		starsCollected = 0;
		isHoldingFingerDown = false;
	}

	void OnEnable()
	{
		Awake();
	}

	IEnumerator ItemDragingFix()
	{
		itemForThisGame.GetComponent<ItemDragScript>().enabled = true;

		yield return new WaitForSeconds(1f);

		itemForThisGame.GetComponent<ItemDragScript>().enabled = false;
	}

	void OnTriggerEnter2D(Collider2D coll)
	{
		if (coll.tag == "Star")
		{
			if (lastColliderName == "" && coll.name == "Star1")
			{
				starsCollected++;
				lastColliderName = "Star1";
				coll.GetComponent<CanvasGroup>().alpha = 0.5f;
				SoundManager.PlaySound("FruitInBlenderSound");
			}
			else if (lastColliderName == "Star1" && coll.name == "Star2")
			{
				starsCollected++;
				lastColliderName = "Star2";
				coll.GetComponent<CanvasGroup>().alpha = 0.5f;
				SoundManager.PlaySound("FruitInBlenderSound");
			}
			else if (lastColliderName == "Star2" && coll.name == "Star3")
			{
				starsCollected++;
				lastColliderName = "Star3";
				coll.GetComponent<CanvasGroup>().alpha = 0.5f;
				SoundManager.PlaySound("FruitInBlenderSound");
			}
			else if (lastColliderName == "Star3" && coll.name == "Star4")
			{
				starsCollected++;
				lastColliderName = "Star4";
				coll.GetComponent<CanvasGroup>().alpha = 0.5f;
				SoundManager.PlaySound("FruitInBlenderSound");
			}
			else if (lastColliderName == "Star4" && coll.name == "Star5")
			{
				starsCollected++;
				lastColliderName = "Star5";
				coll.GetComponent<CanvasGroup>().alpha = 0.5f;
				SoundManager.PlaySound("FruitInBlenderSound");
			}
			else if (lastColliderName == "Star5" && coll.name == "Star6")
			{
				// Win
				gameWon = true;

				coll.GetComponent<CanvasGroup>().alpha = 0.5f;
				isHoldingFingerDown = false;

				CancelInvoke("ShowTutorial");
				tutorialHolder.SetActive(false);

				SoundManager.PlaySound("FruitInBlenderSound");

				// Game finished and close popup menu
				StartCoroutine(CloseToothFillingPopup());

				// TODO remove hole in tooth sprite

			}
			else
			{
				// Spliting by r so that we can get star number
				if (!gameWon && starsCollected < System.Int32.Parse(coll.name.Split('r')[1]))
				{
					lastColliderName = "";
					isHoldingFingerDown = false;
					starsCollected = 0;

					SoundManager.PlaySound("WrongFruitInBlenderSound");

					for (int i = 0; i < stars.Length; i++)
						stars[i].GetComponent<CanvasGroup>().alpha = 1f;
				}
			}
		}
	}

	IEnumerator CloseToothFillingPopup()
	{
		closeFillingWindowButton.interactable = false;

		yield return new WaitForSeconds(1f);

		// Unistavamo partikl karijesa jer ostaje na nekim telefonima iako se iskljuci pomofu animacije
		Destroy(fillingAnimationHolder.transform.Find("CariesPS").gameObject);

		fillingAnimationHolder.Play("CariesExplode", 0, 0);

		int itemIndex = itemForThisGame.targetItems.IndexOf(itemForThisGame.activeGameobject);

		itemForThisGame.itemsDone[itemIndex] = true;

		// Check if this phase is completed
		if (itemForThisGame.CheckIfAllItemsAreFinished())
		{
		 	LevelManager.levelManager.phaseQuestsCompleted[LevelManager.levelManager.currentPhase]++;

//			itemForThisGame.tutorialCheckImageObjectHolder.transform.GetChild(0).GetComponent<Animator>().Play("CheckIconFinished", 0, 0);

			itemForThisGame.finishedUsingItemMarkHolder.GetComponent<Animator>().Play("ItemDoneAnimation", 0, 0);

			if (LevelManager.levelManager.CheckIfPhaseIsFinished())
			{
				LevelManager.levelManager.successParticleHolder.GetComponent<ParticleSystem>().Play();

				// Show next phase button
//				if (LevelManager.levelManager.currentPhase < LevelManager.levelManager.phaseQuests.Count - 1)
//					LevelManager.levelManager.NextPhaseClicked();
			}
		}

		holeInToothImageHolder.GetComponent<Image>().enabled = false;

		yield return new WaitForSeconds(2f);

		closeFillingWindowButton.interactable = true;

		// Show particles aroud close button;
		closeButtonFinishedAnimationHolder.SetActive(true);

		transform.parent.GetComponent<ItemGame>().GameFinished();

//		yield return new WaitForSeconds(2f);
//
//		LevelManager.levelManager.menuManager.ClosePopUpMenu(transform.parent.gameObject);
	}

	public void ShowTutorial()
	{
		tutorialHolder.SetActive(true);
		tutorialHolder.transform.GetChild(0).GetComponent<Animator>().Play("ShowHint", 0, 0);
		Invoke("ShowTutorial", 7f);
	}

	void Update()
	{
		if (Input.GetMouseButtonDown(0))
		{
			isHoldingFingerDown = true;
			CancelInvoke("ShowTutorial");
			tutorialHolder.SetActive(false);
		}

		if (Input.GetMouseButton(0) && !gameWon && isHoldingFingerDown)
		{
			transform.position = Camera.main.ScreenToWorldPoint(Input.mousePosition);
		}

		if (Input.GetMouseButtonUp(0) && !gameWon)
		{
			isHoldingFingerDown = false;

			Invoke("ShowTutorial", 3f);

			lastColliderName = "";

			SoundManager.PlaySound("WrongFruitBlenderedSound");

			for (int i = 0; i < stars.Length; i++)
				stars[i].GetComponent<CanvasGroup>().alpha = 1f;

			starsCollected = 0;
		}
	}
}
