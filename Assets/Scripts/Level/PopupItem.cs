using UnityEngine;
using System.Collections;
using UnityEngine.UI;

///<summary>
///<para>Scene:All/NameOfScene/NameOfScene1,NameOfScene2,NameOfScene3...</para>
///<para>Object:N/A</para>
///<para>Description: Sample Description </para>
///</summary>

public class PopupItem : MonoBehaviour {

	// Item for this popup item
	public GameObject itemForThisPopup;

	// If we need to set the sprite and play animation for last active gameobject
	// public bool needToSetSpriteForLastActiveGameobject;
	public Sprite popupItemSprite;
	public Sprite popupItemSprite2;
	public Color popupItemColor;

	public bool needsWaitTime;
	public float timeWait;

	// If item is unlockable by video
	public bool locked;
	public int lockIndex;

	public string popupItemSound;

	// FIXME ovde napraviti animacija koju pokrece klik na item i da se zameni sprite u animaciji, npr. flaster

	// Popup that needs to close after succesfully played popup item
	public GameObject popup;

	void Awake()
	{
		if (!locked)
		{
			// if item is not locked, just remove video unlock image
			transform.Find("PlasterBGWatchVideo").GetComponent<Image>().enabled = false;
		}
		else
		{
			// If item is already unlocked just remove image and set it to be unlocked
			if (GlobalVariables.unlockables[lockIndex] == (lockIndex * 7 + 3).ToString() || GlobalVariables.allItemsOwned)
			{
				transform.Find("PlasterBGWatchVideo").GetComponent<Image>().enabled = false;
				locked = false;
			}
		}
	}

	public void PopupItemClicked()
	{
		// If not locked do what item is suposed to do
		if (!locked)
		{
			// If its color or sticker then set color or sprite dfor sticker
			if (name == "Color")
			{
				itemForThisPopup.GetComponent<StickerTool>().stickerImageHolder.color = popupItemColor;
				itemForThisPopup.GetComponent<StickerTool>().toothColor = popupItemColor;
			}
			else if (name == "Sticker")
				itemForThisPopup.GetComponent<StickerTool>().stickerImageHolder.sprite = popupItemSprite;
			else if (name == "Thermomether") // This is for tooth paste
			{
				
			}
			else
			{
				if ((!itemForThisPopup.GetComponent<ItemDragScript>().selectorType && itemForThisPopup.GetComponent<HoldItemOverItem>().needSpriteSetAndAnimationPlay) ||
					(name == "Braces" && itemForThisPopup.GetComponent<ItemDragScript>().selectorType && itemForThisPopup.GetComponent<HoldItemOverItem>().needSpriteSetAndAnimationPlay))
				{
					itemForThisPopup.GetComponent<HoldItemOverItem>().spriteThatNeedsToBeSet = popupItemSprite;

					if (popupItemSprite2 != null)
						itemForThisPopup.GetComponent<HoldItemOverItem>().spriteThatNeedsToBeSet2 = popupItemSprite2;
					
					// Check if we are setting bracers for top or bottom teeth
//					if (itemForThisPopup.GetComponent<HoldItemOverItem>().activeGameobject.tag == "LowerTeeth")
//					{
						Quaternion temp = GameObject.Find("TeethLowerRowHolder/TeethUpLeft1").transform.rotation;
						temp.eulerAngles = Vector3.zero;
						GameObject.Find("TeethLowerRowHolder/TeethUpLeft1").transform.rotation = temp;

						temp = GameObject.Find("TeethLowerRowHolder/TeethUpRight1").transform.rotation;
						temp.eulerAngles = new Vector3(0, 180f, 0);
						GameObject.Find("TeethLowerRowHolder/TeethUpRight1").transform.rotation = temp;
//					}
//					else
//					{
						temp = GameObject.Find("TeethUpperRowHolder/TeethUpLeft1").transform.rotation;
						temp.eulerAngles = Vector3.zero;
						GameObject.Find("TeethUpperRowHolder/TeethUpLeft1").transform.rotation = temp;

						temp = GameObject.Find("TeethUpperRowHolder/TeethUpRight1").transform.rotation;
						temp.eulerAngles = new Vector3(0, 180f, 0);
						GameObject.Find("TeethUpperRowHolder/TeethUpRight1").transform.rotation = temp;
//					}

					itemForThisPopup.GetComponent<HoldItemOverItem>().SetSpriteForImageHolderAndPlayAnimation();
				}

				if ((!itemForThisPopup.GetComponent<ItemDragScript>().selectorType && needsWaitTime) ||
					(name == "Braces" && !itemForThisPopup.GetComponent<ItemDragScript>().selectorType && needsWaitTime))
				{
					itemForThisPopup.GetComponent<HoldItemOverItem>().WaitForItemToFinishWorking(timeWait);
				}
				else
				{
					// Check if this phase is completed
					if (itemForThisPopup.GetComponent<HoldItemOverItem>().CheckIfAllItemsAreFinished())
					{
						LevelManager.levelManager.phaseQuestsCompleted[LevelManager.levelManager.currentPhase]++;

						if (LevelManager.levelManager.CheckIfPhaseIsFinished())
						{
							LevelManager.levelManager.successParticleHolder.GetComponent<ParticleSystem>().Play();
						}
					}

					itemForThisPopup.GetComponent<HoldItemOverItem>().EnableMovementForAllItems();
				}

				// Check if selector variable is true and set selected sprite
				if (itemForThisPopup.GetComponent<ItemDragScript>().selectorType)
				{
					itemForThisPopup.GetComponent<HoldItemOverItem>().spriteThatNeedsToBeSet = popupItemSprite;

					if (popupItemSprite2 != null)
						itemForThisPopup.GetComponent<HoldItemOverItem>().spriteThatNeedsToBeSet2 = popupItemSprite2;
					
					itemForThisPopup.GetComponent<ItemDragScript>().selectedSprite = popupItemSprite;
					itemForThisPopup.GetComponent<ItemDragScript>().selectorImage.sprite = popupItemSprite; 
				}
			}

			// Close popup
			LevelManager.levelManager.menuManager.ClosePopUpMenu(popup);
		}
		else
		{
			// AdsManager.itemForUnlocking = gameObject;
			// AdsManager.Instance.IsVideoRewardAvailable();
		}
	}
}
