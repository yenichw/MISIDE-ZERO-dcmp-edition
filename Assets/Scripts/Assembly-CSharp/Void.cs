using UnityEngine;

public class Void : MonoBehaviour
{
	public static Void instance;

	[Header("Managers")]
	public UIManager ui;

	public Loader load;

	public Transitioner trans;

	public SettingsManager settings;

	public FXManager fx;

	public ZoneHandler zone;

	[Header("Variables")]
	public bool alternate;

	private void Awake()
	{
		if (instance != null && instance != this)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		instance = this;
		Object.DontDestroyOnLoad(base.gameObject);
		if (Random.Range(1, 101) > 91)
		{
			Debug.LogWarning("WARNING: VOID PARTICLE LEAK DETECTED. PROCEED WITH CAUTION.");
			alternate = true;
		}
		else
		{
			Debug.Log("Voidway Online.");
		}
	}

	public void DestroyGame()
	{
		Application.Quit();
	}
}
