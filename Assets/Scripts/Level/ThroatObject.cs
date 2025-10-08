using UnityEngine;
using System.Collections;

public class ThroatObject : MonoBehaviour {

	void OnTriggerEnter2D(Collider2D coll)
	{
		if (coll.name == "BlacknessHolder" && transform.childCount > 0 && transform.GetChild(0).GetComponent<BoxCollider2D>() != null)
			transform.GetChild(0).GetComponent<BoxCollider2D>().enabled = true;
	}

	void OnTriggerExit2D(Collider2D coll)
	{
		if (coll.name == "BlacknessHolder" && transform.childCount > 0 && transform.GetChild(0).GetComponent<BoxCollider2D>() != null)
			transform.GetChild(0).GetComponent<BoxCollider2D>().enabled = false;
	}
}
