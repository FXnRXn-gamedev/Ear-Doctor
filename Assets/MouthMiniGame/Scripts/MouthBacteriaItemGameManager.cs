using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class MouthBacteriaItemGameManager : MonoBehaviour {

	// This is one bacteria
//	public GameObject[] bacterias;

	// This will be parent for all bacteria objects
	public GameObject rootObjectsForBacterias;

	// Min and max creation time for bacterias
//	public float maxBacteriaCreationTime;
//	public float minBacteriaCreationTime;

	// Min and max speed of animations for bacterias
//	public float maxBacteriaAnimationSpeed;
//	public float minBacteriaAnimationSpeed;

	// Bacteria creation range
//	public GameObject topLeftBorderForBacteriaCreation;
//	public GameObject bottomRightBorderForBacteriaCreation;

	public float pointsForLevelComplete;
	public static float points;

	public HoldItemOverItem parentItem;
//	public GameObject subitem;

//	public Text bacteriasNumberHolder;
	public GameObject checkMark;

	public GameObject closeButtonFinishedAnimationHolder;

//	public Image progressBar; 
//	public float progressBarFillSpeed;
//	private float onePointFillAmount;

	public static MouthBacteriaItemGameManager gameManager;

	// Itemi za igre
//	public HoldItemOverItem item1;
//	public HoldItemOverItem item2;
//	public HoldItemOverItem item3;

	// FIXME
	void Awake()
	{
		points = 0;

//		if (GlobalVariables.removeAdsOwned)
//			closeButtonFinishedAnimationHolder.transform.parent.GetComponent<RectTransform>().anchoredPosition = new Vector2(-57f, -55f);
		
		gameManager = this;
//		StartGame ();
	}

	void OnEnable()
	{
		if (points < pointsForLevelComplete)
			StartGame();
		else
			checkMark.GetComponent<Animator>().Play("ItemDoneAnimation", 0 , 0);

		// Proveravamo koje su itemi zavrsili koriscenje i setujemo im markove ukoliko su zavrseni
//		if (item1.CheckIfAllItemsAreFinished())
//			item1.finishedUsingItemMarkHolder.GetComponent<Animator>().Play("ItemDoneAnimation");
//		if (item2.CheckIfAllItemsAreFinished())
//			item2.finishedUsingItemMarkHolder.GetComponent<Animator>().Play("ItemDoneAnimation");
//		if (item3.CheckIfAllItemsAreFinished())
//			item3.finishedUsingItemMarkHolder.GetComponent<Animator>().Play("ItemDoneAnimation");
	}

	public void StartGame()
	{
		StartCoroutine(StartGameCoroutine());
	}

	IEnumerator StartGameCoroutine()
	{
		yield return new WaitForSeconds(0.1f);

		// Reset parameters
		// Set points to 0 at the start of the game

//		progressBar.fillAmount = 0;
//		onePointFillAmount = 1 / pointsForLevelComplete;

		// FIXME za sada da bi se mogla igrati ispocetka lepo
		// Destroy all bacterias left
//		for (int i = 0; i < rootObjectsForBacterias.transform.childCount; i++)
//		{
//			Destroy(rootObjectsForBacterias.transform.GetChild(i).gameObject);
//		}

//		CancelInvoke("CreateOneBacteria");

//		yield return new WaitForSeconds(1f);
		
		// Set invocation time for first bacteria
//		float t = Random.Range(0, 1);
		
//		Invoke("CreateOneBacteria", t);
	}

//	public void UpdateProgressBar()
//	{
//		progressBar.fillAmount += progressBarFillSpeed;
//		StartCoroutine(FillProgressBar());
//	}

//	IEnumerator FillProgressBar()
//	{
//		while (progressBar.fillAmount < points * onePointFillAmount - 0.01f)
//		{
//			progressBar.fillAmount += progressBarFillSpeed;
//			yield return new WaitForSeconds(0.02f);
//
//			if (progressBar.fillAmount >= 1)
//				break;
//		}
//	}

	public void CreateOneBacteria()
	{
//		// Desciding bacteria position
//		float xPos = Random.Range(topLeftBorderForBacteriaCreation.GetComponent<RectTransform>().anchoredPosition.x, bottomRightBorderForBacteriaCreation.GetComponent<RectTransform>().anchoredPosition.x);
//		float yPos = Random.Range(topLeftBorderForBacteriaCreation.GetComponent<RectTransform>().anchoredPosition.y, bottomRightBorderForBacteriaCreation.GetComponent<RectTransform>().anchoredPosition.y);
//		Vector2 bacteriaPosition = new Vector2(xPos, yPos);
//
//		int r = Random.Range (0, bacterias.Length);
//
//		// Instanciating one bacteria
//		GameObject b = Instantiate(bacterias[r], bacteriaPosition, bacterias[r].transform.rotation) as GameObject;
//		b.transform.SetParent(rootObjectsForBacterias.transform);
//		b.GetComponent<RectTransform>().localScale = new Vector3(1, 1, 1);
//		b.GetComponent<RectTransform>().anchoredPosition = bacteriaPosition;
//
//		// Set animation speed for this bacteria and play animation
//		float s = Random.Range(minBacteriaAnimationSpeed, maxBacteriaAnimationSpeed);
//		b.transform.GetChild(0).GetComponent<Animator>().speed = s;
//		b.transform.GetChild(0).GetComponent<Animator>().Play("MouthBacteriaJump", 0, 0);
//
//		// One bacteria creates another
//		// Set invocation time for next bacteria and invoke creation of it
//		float t = Random.Range(minBacteriaCreationTime, maxBacteriaCreationTime);
////		Invoke("CreateOneBacteria", t);
	}

	public void GameCompleted()
	{
		StartCoroutine(GameCompletedCoroutine());
	}

	IEnumerator GameCompletedCoroutine()
	{
		parentItem.itemsDone[0] = true;
//		CancelInvoke("CreateOneBacteria");

		// Destroy all bacterias left
		for (int i = 0; i < rootObjectsForBacterias.transform.childCount; i++)
		{
			Transform bacteria = rootObjectsForBacterias.transform.GetChild(i);
			
			if (bacteria.tag == "Bacteria")
			{
				bacteria.GetChild(0).GetComponent<Animator>().speed = 1;
				bacteria.GetChild(0).GetComponent<RectTransform>().localPosition = bacteria.GetChild(0).GetChild (0).GetComponent<RectTransform>().localPosition;
				bacteria.GetChild(0).GetComponent<Animator>().Play ("MouthBacteriaSquashed", 0 , 0);
			}
		}
		
		Debug.Log("Game finished!");

		checkMark.GetComponent<Animator>().Play("ItemDoneAnimation", 0 , 0);

		if (parentItem.CheckIfAllItemsAreFinished())
		{
			LevelManager.levelManager.phaseQuestsCompleted[LevelManager.levelManager.currentPhase]++;

//				parentItem.tutorialCheckImageObjectHolder.transform.GetChild(0).GetComponent<Animator>().Play("CheckIconFinished", 0, 0);

			parentItem.finishedUsingItemMarkHolder.GetComponent<Animator>().Play("ItemDoneAnimation", 0, 0);

			// Show particles aroud close button;
			closeButtonFinishedAnimationHolder.SetActive(true);

			if (LevelManager.levelManager.CheckIfPhaseIsFinished())
			{
				LevelManager.levelManager.successParticleHolder.GetComponent<ParticleSystem>().Play();

				// Show next phase button
//				if (LevelManager.levelManager.currentPhase < LevelManager.levelManager.phaseQuests.Count - 1)
//					LevelManager.levelManager.NextPhaseClicked();
			}
		}

		// Check if main item has finished working


//		SoundManager.Instance.PlaySuccessParticleSound();

		// PLay success particle
//		LevelManager.levelManager.successParticle.GetComponent<ParticleSystem>().Play();

		yield return new WaitForSeconds (1.5f);

//		LevelManager.levelManager.transitionAnimationHolder.GetComponent<Animator>().Play("TransitionAnimation", 0 , 0);

		yield return new WaitForSeconds(0.45f);

		// Finished killing bacterias
//		LevelManager.levelManager.menuManager.ShowMenu(LevelManager.levelManager.doctorMenu);
//		LevelManager.levelManager.FinishedUsingItem();
	}

//	void Update()
//	{
//		if (Input.GetKeyDown(KeyCode.H))
//			StartGame();
//	}
}
