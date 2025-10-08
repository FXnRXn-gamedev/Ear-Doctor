using UnityEngine;
using System.Collections;
using UnityEngine.EventSystems;

public class Bacteria : MonoBehaviour {

	// One can't be squashed more tha one time
	private bool alreadySquashed;

	public bool visible;

	void Awake()
	{
		alreadySquashed = false;
	}

	void OnMouseDown()
	{
		if (visible)
			BacteriaClicked();
	}

	void OnTriggerEnter2D(Collider2D coll)
	{
		if (coll.name == "BlacknessHolder")
			visible = true;
	}

	void OnTriggerExit2D(Collider2D coll)
	{
		if (coll.name == "BlacknessHolder")
			visible = false;
	}

	public void BacteriaClicked()
	{
		if (!alreadySquashed && MouthBacteriaItemGameManager.points < MouthBacteriaItemGameManager.gameManager.pointsForLevelComplete)
		{
			alreadySquashed = true;

			// Add points and play animation
			MouthBacteriaItemGameManager.points++;
//			transform.parent.GetComponent<Animator>().speed = 1;
//			transform.parent.GetComponent<RectTransform>().localPosition = GetComponent<RectTransform>().localPosition;
//			transform.parent.GetComponent<Animator>().Play ("MouthBacteriaSquashed", 0 , 0);
			transform.GetComponent<Animator>().Play ("ExplosionAnimation", 0 , 0);

			SoundManager.PlaySound("BoneMatchedSound");

//			MouthBacteriaItemGameManager.gameManager.bacteriasNumberHolder.text = (MouthBacteriaItemGameManager.gameManager.pointsForLevelComplete - MouthBacteriaItemGameManager.points).ToString();

			// Animate progress bar
//			MouthBacteriaItemGameManager.gameManager.UpdateProgressBar();

			// Check if game is finished
			if (MouthBacteriaItemGameManager.points == MouthBacteriaItemGameManager.gameManager.pointsForLevelComplete)
				MouthBacteriaItemGameManager.gameManager.GameCompleted();
		}
	}
}
