using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Linq;
using System.Xml;
using System;

///<summary>
///<para>Scene:All/NameOfScene/NameOfScene1,NameOfScene2,NameOfScene3...</para>
///<para>Object:N/A</para>
///<para>Description: Sample Description </para>
///</summary>

public class LevelManager : MonoBehaviour {

	public int distanceBetweenItems;
	public int distanceBetweenPhases;

	public GameObject successParticleHolder;

	public List<int> phaseQuests; // index represents current phase, and data means how many quests has this phase
	public List<int> phaseQuestsCompleted; // index represents current phaze, and data means how many quests are completed
	public int currentPhase;

	public GameObject[] phasesHolder; // index represents current phase

	public GameObject previousPhaseButton;
	public GameObject nextPhaseButton;
	public GameObject cameraPhaseButton;
	public Animator phasesAnimator;

	// Items holder animator
	public Animator itemsHolderAnimator;

	// Active item holder so that he can be above everything
	public GameObject activeItem;

	// List of items that are outside of items holder
	public GameObject[] outerItems;
	public GameObject innerItemsHolder;

	// Character holder
	public GameObject characterHolder;
	public Animator characterAnimator;

	// Array of character prefabs and sprites
	public GameObject[] characters;

	public Sprite[] dressingSprites;

	// Settings button holder
	public GameObject settingsButtonHolder;

	// Flash animator
	public Animator flashAnimator;

	// Camera panel holder - it's not actually panel, it's just holder for camera button
	public GameObject cameraPanel;

	public MenuManager menuManager;

	// When taking picture turn hand button holder
	public GameObject turnHandButton;
	public GameObject nextPatientButton;

	// Clock animation holder
	public GameObject clockAnimationHolder;

	// Hand animator holder
	public Animator handAnimator;

	public static LevelManager levelManager;

	public static bool allItemsDone;

	public GameObject injuriesHolder;

	// List of all items
	public GameObject[] allItems;

	// Finished item Using Markers
	public GameObject[] finishedItemsMarkers;

	// Buttons holders
	public GameObject mainButtonsHolder;
	public GameObject woundCloseButton;
	public GameObject bonesCloseButton;
//	public GameObject powderCloseButton;
	public GameObject throatCloseButton;

	// Tutorial holders
	public GameObject tutorialHolder;
	public GameObject tutorialHolder2;

	// CameraButtonItem
	public GameObject cameraButtonItem;

	// items holder FIXME mozda ovo da se nekako izegne, jer mi samo sluzi da ne bi mogao na on pause da mi pozove da otvori usta, tj. character idle
	public GameObject itemsHolder;

	// Dentist
	public GameObject waterInMouth;

	public GameObject sidetoolsHolder;

	public GameObject pictureSavedPopup;

	[HideInInspector]
	public bool toothOneSet;
	[HideInInspector]
	public bool toothTwoSet;

	public bool CheckIfPhaseIsFinished()
	{
		if (phaseQuests[currentPhase] == phaseQuestsCompleted[currentPhase])
		{
			return true;
		}
		else
			return false;
	}

	public IEnumerator ActivatePhase()
	{
		yield return new WaitForSeconds(0.1f);

		for (int i = 0; i < phasesHolder.Length; i++)
		{
			if (i == currentPhase)
				phasesHolder[i].SetActive(true);
			else
			{
				if (phasesHolder[i] != phasesHolder[currentPhase])
					phasesHolder[i].SetActive(false);
			}
		}
	}

	public void PreviousPhaseClicked()
	{
		if (currentPhase > 0)
		{
			if (currentPhase == 2)
			{
				nextPhaseButton.SetActive(true);
				phasesAnimator.Play("Phase3To2", 0, 0);
			}

			currentPhase--;

			if (currentPhase == 0)
			{
				previousPhaseButton.SetActive(false);

				// Swap tools
				phasesAnimator.Play("Phase2To1", 0, 0);
			}
		}
	}

	// 2 represents all phases length, in this case this is correct, we can change to phasesHolder.length, depending of project beacuse some phases are maybe not playable.
	public void NextPhaseClicked()
	{
		StartCoroutine("NextPhaseClickedCoroutine");
	}

	IEnumerator NextPhaseClickedCoroutine()
	{
		yield return new WaitForSeconds(0.5f);

		if (currentPhase <= 3)
		{
			if (currentPhase == 0)
			{
				// Swap tools
				phasesAnimator.Play("Phase1To2", 0, 0);

				finishedItemsMarkers[0].GetComponent<Animator>().Play("ItemNotDone", 0, 0);
				finishedItemsMarkers[1].GetComponent<Animator>().Play("ItemNotDone", 0, 0);
				finishedItemsMarkers[2].GetComponent<Animator>().Play("ItemNotDone", 0, 0);
				finishedItemsMarkers[3].GetComponent<Animator>().Play("ItemNotDone", 0, 0);
				finishedItemsMarkers[4].GetComponent<Animator>().Play("ItemNotDone", 0, 0);

				if (allItems[thisCharacterItemsIndices[3]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[3]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[0];
					allItems[thisCharacterItemsIndices[3]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[3]].transform.localPosition.x + 45f, -635f, 0);
				}

				if (allItems[thisCharacterItemsIndices[4]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[4]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[1];
					allItems[thisCharacterItemsIndices[4]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[4]].transform.localPosition.x + 45f, -635f, 0);
				}

				if (allItems[thisCharacterItemsIndices[5]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[5]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[2];
					allItems[thisCharacterItemsIndices[5]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[5]].transform.localPosition.x + 45f, -635f, 0);
				}

				if (allItems[thisCharacterItemsIndices[6]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[6]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[3];
					allItems[thisCharacterItemsIndices[6]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[6]].transform.localPosition.x + 45f, -635f, 0);
				}

				if (allItems[thisCharacterItemsIndices[7]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[7]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[4];
					allItems[thisCharacterItemsIndices[7]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[7]].transform.localPosition.x + 45f, -635f, 0);
				}
			}

			currentPhase++;

			if (currentPhase == 1)
			{
			}
			else if (currentPhase == 2)
			{

				phasesAnimator.Play("Phase2To3", 0, 0);

				finishedItemsMarkers[0].GetComponent<Animator>().Play("ItemNotDone", 0, 0);
				finishedItemsMarkers[1].GetComponent<Animator>().Play("ItemNotDone", 0, 0);
				finishedItemsMarkers[2].GetComponent<Animator>().Play("ItemNotDone", 0, 0);
				finishedItemsMarkers[3].GetComponent<Animator>().Play("ItemNotDone", 0, 0);
				finishedItemsMarkers[4].GetComponent<Animator>().Play("ItemNotDone", 0, 0);

				if (allItems[thisCharacterItemsIndices[8]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[8]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[0];
					allItems[thisCharacterItemsIndices[8]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[8]].transform.localPosition.x + 45f, -635f, 0);
				}

				if (allItems[thisCharacterItemsIndices[9]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[9]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[1];
					allItems[thisCharacterItemsIndices[9]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[9]].transform.localPosition.x + 45f, -635f, 0);
				}

				if (allItems[thisCharacterItemsIndices[10]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[10]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[2];
					allItems[thisCharacterItemsIndices[10]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[10]].transform.localPosition.x + 45f, -635f, 0);
				}

				if (allItems[thisCharacterItemsIndices[11]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[11]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[3];
					allItems[thisCharacterItemsIndices[11]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[11]].transform.localPosition.x + 45f, -635f, 0);
				}

				if (allItems[thisCharacterItemsIndices[12]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[12]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[4];
					allItems[thisCharacterItemsIndices[12]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[12]].transform.localPosition.x + 45f, -635f, 0);
				}
			}
			else if (currentPhase == 3)
			{
				phasesAnimator.Play("Phase3To4", 0, 0);

				finishedItemsMarkers[0].GetComponent<Animator>().Play("ItemNotDone", 0, 0);
				finishedItemsMarkers[1].GetComponent<Animator>().Play("ItemNotDone", 0, 0);
				finishedItemsMarkers[2].GetComponent<Animator>().Play("ItemNotDone", 0, 0);
				finishedItemsMarkers[3].GetComponent<Animator>().Play("ItemNotDone", 0, 0);
				finishedItemsMarkers[4].GetComponent<Animator>().Play("ItemNotDone", 0, 0);
//
				if (allItems[thisCharacterItemsIndices[13]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[13]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[0];
					allItems[thisCharacterItemsIndices[13]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[13]].transform.localPosition.x + 45f, -635f, 0);
				}

				// Pustamo animaciju karaktera za zoom out
				StartCoroutine("ZoomOutCharacterAndEar");
			}
		}
	}

	IEnumerator SetItemMarkers()
	{
		yield return new WaitForSeconds(0.7f);

	}

	public void DeactivateOuterItemsMovement()
	{
		for (int i = 0; i < outerItems.Length; i++)
		{
			if (outerItems[i].GetComponent<ItemDragScript>() != null)
				outerItems[i].GetComponent<ItemDragScript>().enabled = false;
		}
	}

	public void DeactivateInnerItemsMovement()
	{
		foreach(Transform t in innerItemsHolder.transform)
		{
			if (t.GetComponent<ItemDragScript>() != null)
				t.GetComponent<ItemDragScript>().enabled = false;
		}
	}

	public void ActivateInnerItemsMovement()
	{
		foreach(Transform t in innerItemsHolder.transform)
		{
			if (t.GetComponent<ItemDragScript>() != null)
				t.GetComponent<ItemDragScript>().enabled = true;
		}
	}

	// Open and close settings
	public void OpenSettings()
	{
		if (settingsButtonHolder.transform.GetChild(0).GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).normalizedTime > 1)
			settingsButtonHolder.transform.GetChild(0).GetComponent<Animator>().Play("OpenSettings", 0 , 0);
	}

	public void CloseSettings()
	{
		if (settingsButtonHolder.transform.GetChild(0).GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).normalizedTime > 1)
			settingsButtonHolder.transform.GetChild(0).GetComponent<Animator>().Play("CloseSettings", 0 , 0);
	}

	public void CameraButtonPhaseClicked()
	{
		// Turn off all buttons and panels
		// nextPhaseButton.SetActive(false);
		nextPhaseButton.GetComponent<CanvasGroup>().alpha = 0;
		nextPhaseButton.GetComponent<CanvasGroup>().interactable = false;

		// previousPhaseButton.SetActive(false);
		previousPhaseButton.GetComponent<CanvasGroup>().alpha = 0;
		previousPhaseButton.GetComponent<CanvasGroup>().interactable = false;

		// cameraPhaseButton.SetActive(false);
		cameraPhaseButton.GetComponent<CanvasGroup>().alpha = 0;
		cameraPhaseButton.GetComponent<CanvasGroup>().interactable = false;
	}

	public void NextPatientButtonClicked()
	{
		Application.LoadLevel("CharacterSelect");
	}

	public void PlayClockAnimation()
	{
		StartCoroutine(PlayClockAnimationCoroutine());
	}

	public IEnumerator PlayClockAnimationCoroutine()
	{
		// Play sound 
		SoundManager.PlaySound("SmallClockSound");

		clockAnimationHolder.SetActive(true);
		clockAnimationHolder.transform.GetChild(0).GetComponent<Animator>().Play("SmallClockActive", 0 , 0);

		yield return new WaitForSeconds(3.9f);

		clockAnimationHolder.SetActive(false);
	}

	// Turn hand
	public void ToggleTurnHandButton()
	{
		if (handAnimator.GetCurrentAnimatorStateInfo(0).IsName("FrontToBackTurn"))
			handAnimator.Play("BackToFrontTurn", 0, 0);
		else if (handAnimator.GetCurrentAnimatorStateInfo(0).IsName("BackToFrontTurn"))
			handAnimator.Play("FrontToBackTurn", 0, 0);

		// FIXME test da vidim kad opalim character clothes animaciju
		characterAnimator.Play("CharacterClothes", 0, 0);
	}

	int numberOfPhases;
	List<string> phasesQuests = new List<string>();
	List<int> thisCharacterItemsIndices = new List<int>();
	List<int> itemDependOnThisItemIndices = new List<int>();
	List<int> itemNeedToBeDoneBeforeIndices = new List<int>();

	void Awake()
	{
		allItemsDone = false;

		// Dentist tooth setting
		toothOneSet = false;
		toothTwoSet = false;

		// Creation of phases and elements
		numberOfPhases = 0;
		List<string> phasesQuests = new List<string>();
		string[] thisCharacterItemsIndicesStringValue;
		string[] itemDependOnThisItemStringValue;
		string[] itemNeedToBeDoneBeforeStringValue;

		TextAsset textAsset = (TextAsset) Resources.Load("Levels");  
		XmlDocument xmldoc = new XmlDocument ();
		xmldoc.LoadXml ( textAsset.text );

		XmlNodeList appNodes = xmldoc.SelectNodes("/xml/level");

		foreach (XmlNode node in appNodes)
		{
			if (node.Attributes["id"].Value == (GlobalVariables.selectedCharacterIndex + 1).ToString())
			{
				numberOfPhases = Int32.Parse(node.SelectSingleNode("numberOfPhases").InnerText);
				string[] phasesQuestsString = node.SelectSingleNode("itemsPerPhase").InnerText.Split(',');
				thisCharacterItemsIndicesStringValue = node.SelectSingleNode("itemsList").InnerText.Split(',');
				itemDependOnThisItemStringValue = node.SelectSingleNode("itemDependsOnThisItemList").InnerText.Split(',');
				itemNeedToBeDoneBeforeStringValue = node.SelectSingleNode("itemThatNeedsToBeDoneBeforeThisOne").InnerText.Split(',');

				for (int i = 0; i < phasesQuestsString.Length; i++)
				{
					phasesQuests.Add(phasesQuestsString[i]);
				}

				for (int i = 0; i < thisCharacterItemsIndicesStringValue.Length; i++)
				{
					thisCharacterItemsIndices.Add(Int32.Parse(thisCharacterItemsIndicesStringValue[i]));
					itemDependOnThisItemIndices.Add(Int32.Parse(itemDependOnThisItemStringValue[i]));
					itemNeedToBeDoneBeforeIndices.Add(Int32.Parse(itemNeedToBeDoneBeforeStringValue[i]));
				}
				break;
			}
		}
			
		int tempItemsPlaced = 0;

		// FIXME napisacu ovde deo specifican za ovu igru, posto znam da imam 9 elemenata koje trebam da obavim, tj. 8 pre oblacenja.
		// pa cu jednostavno da zadam dressing itemu poslednja dva elementa koji trebaju da se izvrse pre njega.

		for (int i = 0; i < numberOfPhases; i++)
		{
			// Add number of phase quests and set completed quests to 0
			phaseQuests.Add(Int32.Parse(phasesQuests[i]));
			phaseQuestsCompleted.Add(0);

			switch(phasesQuests[i])
			{
			case "1":
				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i, -600f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					// Set marker
					if (i == 0)
					{
						allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[3];
						allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition.x + 45f, -635f, 0);
					}

					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i, -600f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					tempItemsPlaced++;
				}
				break;
			case "2":
				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i - 110f, -600f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition.x + 45f, -635f, 0);

					// Set marker
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[3];
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition.x + 45f, -635f, 0);


					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i - 70f, -600f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					tempItemsPlaced++;
				}

				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i + 70f, -600f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition.x + 45f, -635f, 0);
					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{

					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i + 70f, -600f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					tempItemsPlaced++;
				}
				break;
			case "3":
				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i - 200f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					if (i == 0)
					{
						allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[0];
						allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition.x + 45f, -635f, 0);
					}

					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i - 200f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					
                        tempItemsPlaced++;
				}

				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					if (i == 0)
					{
						allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[1];
						allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition.x + 45f, -635f, 0);
					}

					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					tempItemsPlaced++;
				}

				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i + 200f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					//allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemStart();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					if (i == 0)
					{
						allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder = finishedItemsMarkers[2];
						allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().finishedUsingItemMarkHolder.transform.localPosition = new Vector3(allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition.x + 45f, -635f, 0);
					}

					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i + 200f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					tempItemsPlaced++;
				}
				break;
			case "4":
				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i - 210f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i - 210f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					tempItemsPlaced++;
				}

				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i - 70f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i - 70f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					tempItemsPlaced++;
				}

				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i + 70f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i + 70f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					tempItemsPlaced++;
				}

				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i + 210f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i + 210f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					tempItemsPlaced++;
				}
				break;
			case "5":
				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i - 280f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					// If item is vide locked disable Holditem and ItemDrag scripts
					if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>() != null)
					{
						if (PlayerPrefs.GetString("Tool" + allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().toolIndex.ToString()) != "Raspakovka")
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().enabled = false;
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().enabled = false;
						}
						else
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().UnlockVideoItem();
						}
					}

					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i - 280f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					// If item is vide locked disable Holditem and ItemDrag scripts
					if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>() != null)
					{
						if (PlayerPrefs.GetString("Tool" + allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().toolIndex.ToString()) != "Raspakovka")
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().enabled = false;
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().enabled = false;
						}
						else
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().UnlockVideoItem();
						}
					}

					tempItemsPlaced++;
				}

				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i - 140f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					// If item is vide locked disable Holditem and ItemDrag scripts
					if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>() != null)
					{
						if (PlayerPrefs.GetString("Tool" + allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().toolIndex.ToString()) != "Raspakovka")
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().enabled = false;
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().enabled = false;
						}
						else
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().UnlockVideoItem();
						}
					}

					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i - 140f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					// If item is vide locked disable Holditem and ItemDrag scripts
					if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>() != null)
					{
						if (PlayerPrefs.GetString("Tool" + allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().toolIndex.ToString()) != "Raspakovka")
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().enabled = false;
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().enabled = false;
						}
						else
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().UnlockVideoItem();
						}
					}

					tempItemsPlaced++;
				}

				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i, -540f, 0);

					// FIXME Ovde za sad stavljam da se proveri ako je item20 odnosno klestada se ne pozove Set i Start, vec cemo to da podesimo kad se otvore usta
					if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].name != "Item20")
					{
						allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
						allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					}
					else
					{
						allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();
					}

					// If item is vide locked disable Holditem and ItemDrag scripts
					if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>() != null)
					{
						if (PlayerPrefs.GetString("Tool" + allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().toolIndex.ToString()) != "Raspakovka")
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().enabled = false;
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().enabled = false;
						}
						else
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().UnlockVideoItem();
						}
					}

					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					// If item is vide locked disable Holditem and ItemDrag scripts
					if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>() != null)
					{
						if (PlayerPrefs.GetString("Tool" + allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().toolIndex.ToString()) != "Raspakovka")
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().enabled = false;
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().enabled = false;
						}
						else
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().UnlockVideoItem();
						}
					}

					tempItemsPlaced++;
				}

				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i + 140f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					// If item is vide locked disable Holditem and ItemDrag scripts
					if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>() != null)
					{
						if (PlayerPrefs.GetString("Tool" + allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().toolIndex.ToString()) != "Raspakovka")
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().enabled = false;
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().enabled = false;
						}
						else
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().UnlockVideoItem();
						}
					}

					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i + 140f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					// If item is vide locked disable Holditem and ItemDrag scripts
					if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>() != null)
					{
						if (PlayerPrefs.GetString("Tool" + allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().toolIndex.ToString()) != "Raspakovka")
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().enabled = false;
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().enabled = false;
						}
						else
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().UnlockVideoItem();
						}
					}

					tempItemsPlaced++;
				}

				if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i + 280f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					// If item is vide locked disable Holditem and ItemDrag scripts
					if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>() != null)
					{
						if (PlayerPrefs.GetString("Tool" + allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().toolIndex.ToString()) != "Raspakovka")
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().enabled = false;
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().enabled = false;
						}
						else
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().UnlockVideoItem();
						}
					}

					tempItemsPlaced++;
				}
				else if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>() != null)
				{
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].transform.localPosition = new Vector3(distanceBetweenPhases * i + 280f, -540f, 0);
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<TapingItem>().SetItemAwake();
					allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().ItemDragAwake();

					// If item is vide locked disable Holditem and ItemDrag scripts
					if (allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>() != null)
					{
						if (PlayerPrefs.GetString("Tool" + allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().toolIndex.ToString()) != "Raspakovka")
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<HoldItemOverItem>().enabled = false;
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<ItemDragScript>().enabled = false;
						}
						else
						{
							allItems[thisCharacterItemsIndices[tempItemsPlaced]].GetComponent<VideoItem>().UnlockVideoItem();
						}
					}

					tempItemsPlaced++;
				}
				break;
			default:
				break;
			}
		}

		// Destroy all other items, but before destroying them destroy their targets.
		for (int i = 0; i < allItems.Length; i++)
		{
			if (!thisCharacterItemsIndices.Contains(i))
			{
				if (allItems[i].GetComponent<HoldItemOverItem>() != null)
				{
					for (int j = 0; j < allItems[i].GetComponent<HoldItemOverItem>().allTargetItems.Count; j++)
					{
						Destroy(allItems[i].GetComponent<HoldItemOverItem>().allTargetItems[j]);
					}

					Destroy(allItems[i]);
				}
				else if (allItems[i].GetComponent<TapingItem>() != null)
				{
					for (int j = 0; j < allItems[i].GetComponent<TapingItem>().allTargetItems.Count; j++)
					{
						Destroy(allItems[i].GetComponent<TapingItem>().allTargetItems[j]);
					}

					Destroy(allItems[i]);
				}
			}
		}

		// Instantiate character
		Vector3 characterOriginalScale = characters[GlobalVariables.selectedCharacterIndex].transform.localScale;
		Vector2 characterOriginalPosition = characters[GlobalVariables.selectedCharacterIndex].GetComponent<RectTransform>().anchoredPosition;
		GameObject go = Instantiate(characters[GlobalVariables.selectedCharacterIndex], Vector3.zero, characters[GlobalVariables.selectedCharacterIndex].transform.rotation) as GameObject;

		// Set parent to character holder
		go.transform.SetParent(characterHolder.transform);

		// Set character scale and position
		go.transform.localScale = characterOriginalScale;
		go.transform.localPosition = characterOriginalPosition;

		// Set character animator
		characterAnimator = go.transform.GetChild(0).GetComponent<Animator>();

		

		injuriesHolder.SetActive(false);

//		GameObject.Find("DressingItem").GetComponent<DressingItem>().itemImageHolder.sprite = dressingSprites[GlobalVariables.selectedCharacterIndex];

		// Set buttons depending if remove ads has been bought
		SetButtonsAcordingToRemoveAds();

		// Set items so be invisible and not interactable
		itemsHolderAnimator.GetComponent<CanvasGroup>().alpha = 0;
		itemsHolderAnimator.GetComponent<CanvasGroup>().interactable = false;

		StartCoroutine(OpenMouthCoroutine());

		levelManager = this;
	}

	public void SetButtonsAcordingToRemoveAds()
	{
		if (GlobalVariables.removeAdsOwned)
		{
			mainButtonsHolder.GetComponent<RectTransform>().anchoredPosition = new Vector2(settingsButtonHolder.GetComponent<RectTransform>().anchoredPosition.x, 130f);
			throatCloseButton.GetComponent<RectTransform>().anchoredPosition = new Vector2(-62f, -59f);
			tutorialHolder.GetComponent<RectTransform>().anchoredPosition = new Vector2(106f, -140f);
			tutorialHolder2.GetComponent<RectTransform>().anchoredPosition = new Vector2(106f, -140f);
		}
	}

	// ---------------------------- Dentist functions -----------------------------------
	public GameObject startGameHandClickHolder;

	public void OpenMouth()
	{
		StartCoroutine(OpenMouthCoroutine());
	}

	public void PlayEarZoomAnimation()
	{
		StartCoroutine("EarZoomInCoroutine");
	}

	public IEnumerator EarZoomInCoroutine()
	{
		yield return new WaitForSeconds(1f);

		GameObject.Find("EarHolder/AnimationHolder").GetComponent<Animator>().Play("BigEarAnimation", 0, 0);
	}

	public IEnumerator ZoomOutCharacterAndEar()
	{
		characterHolder.GetComponent<Animator>().Play("CharacterZoomOutAnimation", 0, 0);

		yield return new WaitForSeconds(0.7f);

		GameObject.Find("EarHolder/AnimationHolder").GetComponent<Animator>().Play("SmallEarAnimation", 0, 0);
	}

	public IEnumerator OpenMouthCoroutine()
	{
		// FIXME First tools arrive
		injuriesHolder.SetActive(true);

		// Wait for sound to finish
		yield return new WaitForSeconds(1f);

		yield return new WaitForSeconds(0.2f);

		// Set items active
		itemsHolder.SetActive(true);

		// Open mouth and show items
		itemsHolderAnimator.Play("ShowItems", 0, 0);

		yield return new WaitForSeconds(0.14f);

		yield return new WaitForSeconds(0.3f);

		// Enable clicking on items by removing cover
		Destroy(GameObject.Find("ItemsCoverImage"));
	}

	public void ActivateWaterInMouth()
	{
	}

	// Promenljive i funkcije za prikazivanje video reklame
	public GameObject showVideoRewardPopup;

	public void ShowVideoRewardPopup()
	{
		menuManager.ShowPopUpMenu(showVideoRewardPopup);
	}

	public void ShowVideo()
	{
		//AdsManager.Instance.ShowVideoReward();
	}

	public void CheckIfItemIsfinishedAndGoToNextPhase(HoldItemOverItem item)
	{
		if (item.CheckIfAllItemsAreFinished() && CheckIfPhaseIsFinished())
		{
			if (currentPhase < phaseQuests.Count - 1)
			{
				StartCoroutine("GoToNextPhaseCoroutine");
			}
			else
			{
				nextPatientButton.SetActive(true); // Ako smo zavrsili sve faze prikazujemo nextphase button
			}
		}
	}

	IEnumerator GoToNextPhaseCoroutine()
	{
		yield return new WaitForSeconds(0.7f);
		NextPhaseClicked();
	}
}

