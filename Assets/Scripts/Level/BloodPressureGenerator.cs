using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using UnityEngine.EventSystems;

///<summary>
///<para>Scene:All/NameOfScene/NameOfScene1,NameOfScene2,NameOfScene3...</para>
///<para>Object:N/A</para>
///<para>Description: Sample Description </para>
///</summary>

public class BloodPressureGenerator : MonoBehaviour, IPointerDownHandler, IPointerUpHandler  {

	public int upperPressure;
	public int lowerPressure;
	public int heartRate;

	public Text bloodPressureText;

	IEnumerator ChangeValues()
	{
		upperPressure = Random.Range (100, 139);
		lowerPressure = Random.Range (65, 95);
		heartRate = Random.Range (55, 90);

		string s = upperPressure.ToString() + "\n" + lowerPressure.ToString() + "\n" + heartRate.ToString();

		bloodPressureText.text = s;

		yield return new WaitForSeconds(0.1f);

		StartCoroutine("ChangeValues");
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (GetComponent<TapingItem>().tapsOnItem == 0 && GetComponent<TapingItem>().readyForTapping)
			StartChangingValues();

		if (GetComponent<TapingItem>().tapsOnItem == GetComponent<TapingItem>().tapsNeeded - 1)
			StartCoroutine(StopChangingValues());
	}

	public void OnPointerUp(PointerEventData eventData)
	{

	}

	public void StartChangingValues()
	{
		StartCoroutine("ChangeValues");
	}

	IEnumerator StopChangingValues()
	{
		yield return new WaitForSeconds (0.7f);

		StopCoroutine("ChangeValues");
	}
}
