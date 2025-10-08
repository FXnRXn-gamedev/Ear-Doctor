using UnityEngine;
using System.Collections;
using UnityEngine.UI;

///<summary>
///<para>Scene:All/NameOfScene/NameOfScene1,NameOfScene2,NameOfScene3...</para>
///<para>Object:N/A</para>
///<para>Description: Sample Description </para>
///</summary>

// Same as ItemDrag.cs but with mouse events
public class BlacknesDragScript : MonoBehaviour {

	public float draggingSpeed;

	public bool isHoldingItem;

	public Vector3 startPosition;

	public Vector3 offsetVector;

	public bool scaleWhenGrabbed;
	public Vector3 scaleVector;

	public bool returnToStartPosition;

	public bool returningToStartPosition;

    Vector3 topLimit;

    void Start()
    {
        topLimit = Camera.main.WorldToScreenPoint(GameObject.Find("Canvas/TopLimit").transform.position);
    }

	public void ItemDragAwake()
	{
		isHoldingItem = false;
		startPosition = transform.localPosition;
		returningToStartPosition = false;
	}

	void OnMouseDown()
	{
		isHoldingItem = true;

		if (scaleWhenGrabbed)
			transform.localScale = scaleVector;

		//returningToStartPosition = false;
	}

	void OnMouseUp()
	{
		isHoldingItem = false;

		if (scaleWhenGrabbed)
			transform.localScale = new Vector3(1f, 1f, 1f);

		returningToStartPosition = true;
	}

	public void OnApplicationPause(bool paused)
	{
		isHoldingItem = false;

		if (scaleWhenGrabbed)
			transform.localScale = new Vector3(1f ,1f, 1f);

		returningToStartPosition = true;
	}

	void Update()
	{
		if (isHoldingItem)
		{
			Vector3 screenPoint = (Vector3)Input.mousePosition + offsetVector;
			screenPoint.z = 70f;

            if (screenPoint.y >= topLimit.y)
                screenPoint.y = topLimit.y;

			transform.position = Vector3.Lerp(transform.position, Camera.main.ScreenToWorldPoint(screenPoint), draggingSpeed * Time.deltaTime);
		}

		if (!isHoldingItem && returnToStartPosition && returningToStartPosition)
		{
			Vector3 screenPoint = startPosition;
			screenPoint.z = 70f;

			transform.localPosition = Vector3.Lerp(transform.localPosition, screenPoint, draggingSpeed * Time.deltaTime / 1.5f);

			if (Vector3.Distance(transform.localPosition, screenPoint) < 0.2f)
			{
				transform.localPosition = screenPoint;
				returningToStartPosition = false;

				// If item target need swaping
				if (GetComponent<HoldItemOverItem>() != null && GetComponent<HoldItemOverItem>().swapItemGraphics)
				{
					GetComponent<HoldItemOverItem>().activeItemGraphicsHolder.SetActive(false);
					GetComponent<HoldItemOverItem>().inactiveItemGraphicsHoler.SetActive(true);
				}
			}
		}
	}
}
