using UnityEngine;
using System.Collections;
using UnityEngine.UI;
using System.Linq;

public class TestisZaMenjanjePrefabova : MonoBehaviour {

	public Texture testisOriginal;
	public Texture testisNova;

	Sprite[] sprajtoviOriginal;
	Sprite[] sprajtoviNova;

	public void Awake()
	{
		sprajtoviOriginal = Resources.LoadAll<Sprite>(testisOriginal.name);
		sprajtoviNova = Resources.LoadAll<Sprite>(testisNova.name);
		SetujSprajt(gameObject);
	}

	public void SetujSprajt(GameObject obj)
	{
		if (obj.transform.childCount > 0)
		{
			if (obj.GetComponent<Image>() != null)
			{
				for (int i = 0; i < sprajtoviOriginal.Length; i++)
				{
					if (sprajtoviOriginal[i] == obj.GetComponent<Image>().sprite)
					{
						obj.GetComponent<Image>().sprite = sprajtoviNova[i];
						break;
					}
				}
			}

			foreach (Transform t in obj.transform)
				SetujSprajt(t.gameObject);
		}
		else
		{
			if (obj.GetComponent<Image>() != null)
			{
				for (int i = 0; i < sprajtoviOriginal.Length; i++)
				{
					if (sprajtoviOriginal[i] == obj.GetComponent<Image>().sprite)
					{
						obj.GetComponent<Image>().sprite = sprajtoviNova[i];
						break;
					}
				}
			}
		}
	}
//
//	void Update()
//	{
//		if (Input.GetKeyDown(KeyCode.S))
//			SetujSprajt(gameObject);
//	}
}
