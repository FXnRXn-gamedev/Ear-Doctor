using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.EventSystems;

///<summary>
///<para>Scene:All/NameOfScene/NameOfScene1,NameOfScene2,NameOfScene3...</para>
///<para>Object:N/A</para>
///<para>Description: Sample Description </para>
///</summary>

public class ClickItem : MonoBehaviour, IPointerDownHandler {

	public GameObject actualItemGraphics;
	public GameObject miniGameNotPlayedGraphics;
	public bool miniGameCompleted;
	public GameObject miniGamePanel;

	void Start()
	{
		GetComponent<ItemDragScript>().enabled = false;
		GetComponent<HoldItemOverItem>().enabled = false;
		actualItemGraphics.SetActive(false);
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (!miniGameCompleted)
		{
			GetComponent<ItemDragScript>().enabled = false;
			GetComponent<ItemDragScript>().isHoldingItem = false;
			GetComponent<ItemDragScript>().returningToStartPosition = true;
			GetComponent<HoldItemOverItem>().enabled = false;
			LevelManager.levelManager.menuManager.ShowPopUpMenu(miniGamePanel);
		}
	}

	public void SwapGraphicsWhenMiniGameIsCompleted()
	{
		miniGameCompleted = true;
		actualItemGraphics.SetActive(true);
		miniGameNotPlayedGraphics.SetActive(false);
		GetComponent<ItemDragScript>().enabled = true;
		GetComponent<HoldItemOverItem>().enabled = true;
		GetComponent<ClickItem>().enabled = false;
		GetComponent<HoldItemOverItem>().anim = actualItemGraphics.GetComponent<Animator>();
	}
}
