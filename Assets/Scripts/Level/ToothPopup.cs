using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Collections.Generic;

public class ToothPopup : MonoBehaviour {

	public HoldItemOverItem clampItem;
	public GameObject popup;

	void OnEnable()
	{
		GetComponent<Button>().enabled = true;
	}

	public void ToothSelected()
	{
		// Disable button components
		foreach (Transform t in transform.parent)
		{
			if (t.GetComponent<Button>() != null)
				t.GetComponent<Button>().enabled = false;
		}

		// If its first tooth, find tooth image and set sprite
		if (popup.name == "Tooth1Select")
		{
			if (clampItem.targetItems[0].name == "RottenTooth1")
			{
				clampItem.targetItems[0].transform.GetChild(0).GetChild(1).GetComponent<BoxCollider2D>().enabled = true;
				clampItem.targetItems[0].transform.GetChild(0).GetChild(1).GetChild(0).GetComponent<BoxCollider2D>().enabled = true;
				clampItem.targetItems[0].transform.GetChild(0).GetChild(1).GetComponent<Image>().sprite = GetComponent<Image>().sprite;
				clampItem.targetItems[0].transform.GetChild(0).GetChild(1).GetComponent<Image>().color = Color.white;
				clampItem.targetItems[0].transform.GetChild(0).gameObject.SetActive(true);
			}
			else
			{
				clampItem.targetItems[1].transform.GetChild(0).GetChild(1).GetComponent<BoxCollider2D>().enabled = true;
				clampItem.targetItems[1].transform.GetChild(0).GetChild(1).GetChild(0).GetComponent<BoxCollider2D>().enabled = true;
				clampItem.targetItems[1].transform.GetChild(0).GetChild(1).GetComponent<Image>().sprite = GetComponent<Image>().sprite;
				clampItem.targetItems[1].transform.GetChild(0).GetChild(1).GetComponent<Image>().color = Color.white;
				clampItem.targetItems[1].transform.GetChild(0).gameObject.SetActive(true);
			}

			LevelManager.levelManager.toothOneSet = true;
		}
		else if (popup.name == "Tooth2Select")
		{
			if (clampItem.targetItems[0].name == "RottenTooth2")
			{
				clampItem.targetItems[0].transform.GetChild(0).GetChild(1).GetComponent<BoxCollider2D>().enabled = true;
				clampItem.targetItems[0].transform.GetChild(0).GetChild(1).GetChild(0).GetComponent<BoxCollider2D>().enabled = true;
				clampItem.targetItems[0].transform.GetChild(0).GetChild(1).GetComponent<Image>().sprite = GetComponent<Image>().sprite;
				clampItem.targetItems[0].transform.GetChild(0).GetChild(1).GetComponent<Image>().color = Color.white;
				clampItem.targetItems[0].transform.GetChild(0).gameObject.SetActive(true);
				clampItem.targetItems[0].transform.GetChild(0).GetChild(1).localScale = new Vector3(-1f, 1f, 1f);
			}
			else
			{
				clampItem.targetItems[1].transform.GetChild(0).GetChild(1).GetComponent<BoxCollider2D>().enabled = true;
				clampItem.targetItems[1].transform.GetChild(0).GetChild(1).GetChild(0).GetComponent<BoxCollider2D>().enabled = true;
				clampItem.targetItems[1].transform.GetChild(0).GetChild(1).GetComponent<Image>().sprite = GetComponent<Image>().sprite;
				clampItem.targetItems[1].transform.GetChild(0).GetChild(1).GetComponent<Image>().color = Color.white;
				clampItem.targetItems[1].transform.GetChild(0).gameObject.SetActive(true);
				clampItem.targetItems[1].transform.GetChild(0).GetChild(1).localScale = new Vector3(-1f, 1f, 1f);
			}

			LevelManager.levelManager.toothTwoSet = true;
		}

		if (LevelManager.levelManager.toothOneSet && LevelManager.levelManager.toothTwoSet)
		{
			if (!clampItem.finishedUsingItemMarkHolder.GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("ItemDoneAnimation"))
				clampItem.finishedUsingItemMarkHolder.GetComponent<Animator>().Play("ItemDoneAnimation", 0, 0);
			
		}

		// Set clamp items to be active again, because we can pull tooth again
		for (int i = 0; i < clampItem.itemsDone.Count; i++)
		{
			clampItem.itemsDone[i] = false;
		}

		SoundManager.PlaySound("ButtonClick");

		LevelManager.levelManager.menuManager.ClosePopUpMenu(popup);
	}
}
