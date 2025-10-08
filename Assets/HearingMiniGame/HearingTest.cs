using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HearingTest : MonoBehaviour {

	public AudioSource pianoSound;
	public AudioSource drumSound;
	public AudioSource violinSound;
	public AudioSource guitarSound;

	public int testingSoundIndex;

	public Animator buttonsAnimator;

	public bool gameStarted;

	public bool closedByPlayer;

	public HoldItemOverItem itemForThisGame;

	void Awake()
	{
		closedByPlayer = false;
		gameStarted = false;
	}

	void OnEnable()
	{
		StartGame();
	}

	public void StartGame()
	{
		StartCoroutine("StartGameCoroutine");
	}

	public IEnumerator StartGameCoroutine()
	{
		yield return new WaitForSeconds(0.5f);

		buttonsAnimator.Play("ButtonsArrive", 0, 0);

		yield return new WaitForSeconds(2f);

		SoundManager.Instance.menuMusic.volume = 0f;

		// Trazimo zvuk koji cemo da pustimo
		testingSoundIndex = Random.Range(0, 4);

		switch (testingSoundIndex)
		{
		case 0:
			pianoSound.Play();
			break;
		case 1:
			drumSound.Play();
			break;
		case 2:
			violinSound.Play();
			break;
		case 3:
			guitarSound.Play();
			break;
		default:
			pianoSound.Play();
			break;
		}

		gameStarted = true;
	}

	public void SoundSelected(int soundIndex)
	{
		if (gameStarted)
		{
			// Imamo pogodak
			if (soundIndex == testingSoundIndex)
			{
				switch (testingSoundIndex)
				{
				case 0:
					pianoSound.Stop();
					buttonsAnimator.Play("CorrectSoundPiano", 0, 0);
					break;
				case 1:
					drumSound.Stop();
					buttonsAnimator.Play("CorrectSoundDrums", 0, 0);
					break;
				case 2:
					violinSound.Stop();
					buttonsAnimator.Play("CorrectSoundViolin", 0, 0);
					break;
				case 3:
					guitarSound.Stop();
					buttonsAnimator.Play("CorrectSoundGuitar", 0, 0);
					break;
				default:
					pianoSound.Stop();
					buttonsAnimator.Play("CorrectSoundPiano", 0, 0);
					break;
				}

				gameStarted = false;
				itemForThisGame.itemsDone[0] = true;

				SoundManager.PlaySound("SmallParticle");

				if (itemForThisGame.CheckIfAllItemsAreFinished())
				{
					LevelManager.levelManager.phaseQuestsCompleted[LevelManager.levelManager.currentPhase]++;

					itemForThisGame.finishedUsingItemMarkHolder.GetComponent<Animator>().Play("ItemDoneAnimation", 0, 0);

					if (LevelManager.levelManager.CheckIfPhaseIsFinished())
					{
						LevelManager.levelManager.successParticleHolder.GetComponent<ParticleSystem>().Play();
					}
				}

				itemForThisGame.GetComponent<ItemDragScript>().enabled = true;
				itemForThisGame.GetComponent<ItemDragScript>().isHoldingItem = false;
				itemForThisGame.GetComponent<ItemDragScript>().returningToStartPosition = true;
			}
			else // Promasaj
			{
				gameStarted = false;
				buttonsAnimator.Play("WrongChoice", 0, 0);

				SoundManager.PlaySound("WrongFruitBlenderedSound");

				// Stopiramo zvuk
				switch (testingSoundIndex)
				{
				case 0:
					pianoSound.Stop();
					break;
				case 1:
					drumSound.Stop();
					break;
				case 2:
					violinSound.Stop();
					break;
				case 3:
					guitarSound.Stop();
					break;
				default:
					pianoSound.Stop();
					break;
				}
			}

			SoundManager.Instance.menuMusic.volume = 1f;
		}
	}

	public void RestartGame()
	{
		StartCoroutine("RestartGameCoroutine");
	}

	IEnumerator RestartGameCoroutine()
	{
		buttonsAnimator.Play("RestartGame", 0 , 0);

		yield return new WaitForSeconds(2.5f);

		SoundManager.Instance.menuMusic.volume = 0f;

		// Trazimo zvuk koji cemo da pustimo
		testingSoundIndex = Random.Range(0, 4);

		switch (testingSoundIndex)
		{
		case 0:
			pianoSound.Play();
			break;
		case 1:
			drumSound.Play();
			break;
		case 2:
			violinSound.Play();
			break;
		case 3:
			guitarSound.Play();
			break;
		default:
			pianoSound.Play();
			break;
		}

		gameStarted = true;
	}

	public void CloseButtonAction()
	{
		buttonsAnimator.Play("Empty", 0, 0);

		gameStarted = false;

		// Stopiramo zvuk
		switch (testingSoundIndex)
		{
		case 0:
			pianoSound.Stop();
			break;
		case 1:
			drumSound.Stop();
			break;
		case 2:
			violinSound.Stop();
			break;
		case 3:
			guitarSound.Stop();
			break;
		default:
			pianoSound.Stop();
			break;
		}

		SoundManager.Instance.menuMusic.volume = 1f;
	}
}
