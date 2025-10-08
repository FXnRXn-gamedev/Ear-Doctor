using UnityEngine;
using System.Collections;
using UnityEngine.UI;

///<summary>
///<para>Scene:All/NameOfScene/NameOfScene1,NameOfScene2,NameOfScene3...</para>
///<para>Object:N/A</para>
///<para>Description: Sample Description </para>
///</summary>

public class GlobalVariables : MonoBehaviour {
	
	public static string applicationID;

	public static bool quitGame;

	public static bool startInterstitialShown;

	public static int selectedCharacterIndex;
	public static int lastUnlockedCharacterIndex;

	public static bool unlockNewLevelWhenLastLevelPassed;

	// Indices for unlockables
	public static string[] unlockables;

	public static bool playLoadingDepart;

	public static bool playCharacterUnlockAnimation;

	public static string[] characterLocks;

	public static bool watchingVideoForPotion;
	public static bool watchingVideoForToolUnlock;
	public static bool watchingVideoForCharacter;
	public static int videoCharacterIndex;

	// Inapps variables
	public static bool allLevelsOwned;
	public static bool removeAdsOwned;
	public static bool allItemsOwned;
	public static bool fullGameOwned;

	public static string allLevelsPrice;
	public static string removeAdsPrice;
	public static string allItemsPrice;
	public static string fullGamePrice;
	public static string specialOfferPrice;

	public static string defaultAllLevelsPrice;
	public static string defaultRemoveAdsPrice;
	public static string defaultAllItemsPrice;
	public static string defaultFullGamePrice;
	public static string defaultSpecialOfferPrice;

	// CMS ID Constants
	public const int BANNER_ID = 1;
	public const int NEXT_SCENE = 2;
	public const int PHOTO_TAKEN = 3;
	public const int APP_EXIT = 5;
	public const int VIDEO_REWARD = 6;
	public const int PATIENT_FINISHED = 7;
	public const int HOME = 8;

	public static GlobalVariables globalVariables;

	// Use this for initialization
	void Awake () {

		// Set unlocking type
		unlockNewLevelWhenLastLevelPassed = true;

		playCharacterUnlockAnimation = false;

		// Turn off multitouch
		Input.multiTouchEnabled = false;

		playLoadingDepart = false;

		// Items for unlocking with videos
		if (!PlayerPrefs.HasKey("Unlockables"))
		{
			unlockables = new string[92];

			for (int i = 0; i < unlockables.Length; i++)
				unlockables[i] = "0";

			PlayerPrefs.SetString("Unlockables", string.Join(",", GlobalVariables.unlockables));
		}
		else
		{
			unlockables = PlayerPrefs.GetString("Unlockables").Split(',');
		}

		DontDestroyOnLoad(gameObject);
		#if UNITY_ANDROID || UNITY_EDITOR_WIN
		applicationID = "com.Little.Dentist.Braces.Surgery.For.Kids";
		#elif UNITY_IOS
		applicationID = "bundle.ID";
		#endif

		// Set lock string
		if (!PlayerPrefs.HasKey("Karakteri"))
		{
			PlayerPrefs.SetString("Karakteri", "ja,ja,nein,nein,nein,nein,nein,nein,nein,nein");
			characterLocks = "ja,ja,nein,nein,nein,nein,nein,nein,nein,nein".Split(',');
			lastUnlockedCharacterIndex = 0;
		}
		else
		{
			// FIXME otkomentarisati ovo characterLocks = PlayerPrefs.GetString("Karakteri").Split(',');
//			 characterLocks = "ja,sugi,bugi,botko,smotko,tatko,ratko,bulatko,bekrim,gazmen".Split(',');
			characterLocks = PlayerPrefs.GetString("Karakteri").Split(',');

			for (int i = 0; i < characterLocks.Length; i++)
			{
				if (characterLocks[i] == "nein")
				{
					lastUnlockedCharacterIndex = i - 1;
					Debug.Log(i);
					break;
				}
			}
		}
			
		// Set inapps prefs
		if (!PlayerPrefs.HasKey("nemareklama"))
		{
			removeAdsOwned = false;
			PlayerPrefs.SetString("nemareklama", "0");
		}
		else
		{
			if (PlayerPrefs.GetString("nemareklama") == "tacno")
				removeAdsOwned = true;
			else
				removeAdsOwned = false;
		}

		selectedCharacterIndex = 0;

		// FIXME test pa su sve na true
		allLevelsOwned = false;
		allItemsOwned = false;
		fullGameOwned = false;

		defaultAllItemsPrice = "$1.99";
		defaultAllLevelsPrice = "$2.99";
		defaultRemoveAdsPrice = "$1.99";
		defaultFullGamePrice = "$3.99";
		defaultSpecialOfferPrice = "$2.99";

		allItemsPrice = defaultAllItemsPrice;
		allLevelsPrice = defaultAllLevelsPrice;
		removeAdsPrice= defaultRemoveAdsPrice;
		fullGamePrice = defaultFullGamePrice;
		specialOfferPrice = defaultSpecialOfferPrice;

		watchingVideoForPotion = false;
		watchingVideoForToolUnlock = false;

		quitGame = false;
		startInterstitialShown = false;

		// MInja TEST FIXME BRISI
//		PlayerPrefs.SetString("Tool1", "Raspakovka");
//		PlayerPrefs.SetString("Tool2", "Raspakovka");
//		PlayerPrefs.SetString("Tool0", "Raspakovka");

		globalVariables = this;
	}


	public void DisableLog(string msg)
	{
		Debug.unityLogger.logEnabled = false;
	}
}
