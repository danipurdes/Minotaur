using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using System.Collections;

public class AnyKey : MonoBehaviour {

	public InputAction AnyAction;

	// Use this for initialization
	void Start () {
	
	}

	void OnEnable()
	{
		AnyAction.Enable();
	}

	void OnDisable()
	{
		AnyAction.Enable();
	}
	
	// Update is called once per frame
	void Update () {
		if (AnyAction.WasPerformedThisFrame()) {
			SceneManager.LoadScene ("Game");
		}
	}
}
