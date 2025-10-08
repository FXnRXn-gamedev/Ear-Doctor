using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System;

///<summary>
///<para>Scene:All/NameOfScene/NameOfScene1,NameOfScene2,NameOfScene3...</para>
///<para>Object:N/A</para>
///<para>Description: Sample Description </para>
///</summary>

public class AnimEvents : MonoBehaviour {

	public double thermometerValue = 35.5;
	public Text thermometerText;
	public Image objectImage;
	public Sprite transparentSprite;

	public void LoadScene()
	{
		Application.LoadLevel("Loading");
	}

	public void PlayButtonClickSound(bool playButtonSound)
	{
		if (playButtonSound)
			SoundManager.PlaySound("ButtonClick");
	}

	public void AddValueToThemometer()
	{
		thermometerValue += 0.2;

		thermometerText.text = Math.Round((thermometerValue + 0.2), 1).ToString();
	}

	public void PlaySound(string soundName)
	{
		SoundManager.PlaySound(soundName);
	}

	public void StopSound(string soundName)
	{
		SoundManager.StopSound(soundName);
	}

	public void SetOrderInLayer()
	{
		transform.parent.GetComponent<Canvas>().overrideSorting = true;
		transform.parent.GetComponent<Canvas>().sortingOrder = 2;
	}

	public void OpenPopup(int orderInDisabledObjects)
	{
		LevelManager.levelManager.menuManager.ShowPopUpMenu(LevelManager.levelManager.menuManager.disabledObjects[orderInDisabledObjects]);
	}

	public void SetImageToBeTransparent()
	{
		objectImage.sprite = transparentSprite;
	}

	public void PlayBurgijaSound()
	{
		SoundManager.PlaySound("BlanketSound");
	}

	public void StopBurgijaSound()
	{
		SoundManager.StopSound("BlanketSound");
	}

	public void PlayVadjenjeZuba()
	{
		SoundManager.PlaySound("ThermometerSound");
	}

	public void TurnOffAnimatorComponent()
	{
		GetComponent<Animator>().enabled = false;
	}
}
