using UnityEngine;
using System.Collections;
using UnityEngine.UI;

public class Rendgen : MonoBehaviour {

	// x ray bones image
	public GameObject bonesImage;

	// Declares if we are holding rendgen or not
	public bool holdingRendgen;

	// Offset from mouse pointer to center of rendgen image
	public Vector3 mouseOffset;

	// Difference between bones image position and rendgen position
	public Vector3 bonesStartPositionOffset;

	// Declares if we found broken bone
	public bool brokenBoneFound;

	private Vector3 rendgenStartPosition;
	private Vector3 bonesStartPosition;

	private bool returningToStartPosition;

//	public GameObject bandagePlace;


	void Start()
	{
		holdingRendgen = false;
		brokenBoneFound = false;
		returningToStartPosition = false;

		//rendgenStartPosition = GetComponent<RectTransform>().anchoredPosition;
		rendgenStartPosition = transform.localPosition;
		////////bonesStartPosition = bonesImage.GetComponent<RectTransform>().anchoredPosition;
		// bonesStartPosition = -GetComponent<RectTransform>().anchoredPosition;
		bonesStartPosition = -transform.localPosition;

		bonesStartPositionOffset = bonesImage.transform.localPosition + transform.localPosition;

//		bandagePlace = LevelManager.levelManager.patient.GetComponent<Patient>().bandagePlace;
		// bandagePlace.GetComponent<RectTransform>().anchoredPosition = bonesImage.GetComponent<BoxCollider2D>().center;

		SetStartPosition();
	}

	public void SetStartPosition()
	{
		brokenBoneFound = false;
		holdingRendgen = false;

		//GetComponent<RectTransform>().anchoredPosition = rendgenStartPosition;
		transform.localPosition = rendgenStartPosition;
		//bonesImage.GetComponent<RectTransform>().anchoredPosition = bonesStartPosition;
		bonesImage.transform.localPosition = bonesStartPosition;
			
		GetComponent<BoxCollider2D>().enabled = true;
	}

//	public void OnMouseDown()
//	{
//		holdingRendgen = true;
//
//		mouseOffset = transform.position - Input.mousePosition;
//		mouseOffset = Vector3.zero;
//
//		//GetComponent<ItemDragScript>().enabled = false;
//
//		returningToStartPosition = false;
//	}

//	public void OnMouseUp()
//	{
//		holdingRendgen = false;
//
//		mouseOffset = Vector3.zero;
//
//		//GetComponent<ItemDragScript>().enabled = true;
//
//		returningToStartPosition = true;
//	}

	public void MoveRendgen()
	{
		// transform.position = Input.mousePosition + mouseOffset;

//		Vector3 screenPoint = (Vector3)Input.mousePosition + mouseOffset;
//		screenPoint.z = 100f;
//		transform.position = Camera.main.ScreenToWorldPoint(screenPoint);

		//bonesImage.GetComponent<RectTransform>().anchoredPosition = -transform.GetComponent<RectTransform>().anchoredPosition + bonesStartPositionOffset;
		//bonesImage.transform.localPosition = -transform.localPosition + bonesStartPositionOffset;



		bonesImage.transform.localPosition = -transform.localPosition - transform.parent.localPosition;
	}

//	void OnTriggerEnter2D(Collider2D coll)
//	{
//		if (coll.name == "BonesImage")
//		{
//			// SoundManager.Instance.PlayBrokenBoneFoundSound();
//
//			Debug.Log("Pronadjen prelom!");
//			brokenBoneFound = true;
//			GetComponent<BoxCollider2D>().enabled = false;
//			GetComponent<Animator>().Play ("RendgenFound", 0, 0);
//			StartCoroutine(WaitForFinishedUsingItem());
//		}
//	}
//	void OnTriggerEnter2D(Collider2D coll)
//	{
//		if (coll.name == "RendgenPosition")
//		{
//			// brokenBoneFound = true;
//			StartCoroutine(BoneFoundCoroutine(coll.transform.localPosition));
//		}
//	}

//	void OnTriggerExit2D(Collider2D coll)
//	{
////		if (coll.name == "RendgenPosition")
////			brokenBoneFound = false;
//	}

//	IEnumerator BoneFoundCoroutine(Vector3 targetPosition)
//	{
//		brokenBoneFound = true;
//
//		float counter = 0;
//
//		// Move bonesImage to the center
//		while (counter < 0.5f)
//		{
////			bonesImage.transform.localPosition = -transform.localPosition;
//
//			bonesImage.transform.localPosition = Vector3.MoveTowards(-bonesImage.transform.localPosition, targetPosition, 10f);
//
//			counter += 0.02f;
//			yield return new WaitForSeconds(0.02f);
//		}
//
//		brokenBoneFound = false;
//	}

//	IEnumerator WaitForFinishedUsingItem()
//	{
//		yield return new WaitForSeconds (1f);
//
//		brokenBoneFound = false;
//		// LevelManager.levelManager.FinishedUsingItem();
//	}

	void LateUpdate()
	{
//		if (Input.GetMouseButton(0) && holdingRendgen && !brokenBoneFound)
		MoveRendgen();

//		if (returningToStartPosition)
//		{
//			bonesImage.transform.localPosition = -transform.localPosition;
//		}
	}

}
