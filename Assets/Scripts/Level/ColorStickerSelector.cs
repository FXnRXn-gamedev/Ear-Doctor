using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class ColorStickerSelector : MonoBehaviour {

	public bool isSticker; // true if sticker false if color

	public Color toothColor;
	public Sprite stickerSprite;

	public GameObject tool;

	public void SetStickerOrColor()
	{
		// First case if we are selecting sticker
		if (isSticker && stickerSprite != null)
		{
			tool.GetComponent<StickerTool>().stickerImageHolder.sprite = stickerSprite;
		}
	}
}
