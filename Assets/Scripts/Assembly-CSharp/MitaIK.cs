using RootMotion.FinalIK;
using UnityEngine;

public class MitaIK : MonoBehaviour
{
	public enum Type
	{
		All = 0,
		Body = 1,
		Head = 2
	}

	public Transform face;

	public FBBIKFunctions fbbFunctions;

	public FullBodyBipedIK fbb;

	public GrounderFBBIK grounder;

	public LookAtIK lookAt;

	public LAIKFunctions laikFunctions;

	public MitaLook mitaLook;

	public Transform itemR;

	public Transform ItemL;

	private void Awake()
	{
		fbbFunctions = GetComponent<FBBIKFunctions>();
		fbb = GetComponentInChildren<FullBodyBipedIK>();
		grounder = GetComponentInChildren<GrounderFBBIK>();
		lookAt = GetComponentInChildren<LookAtIK>();
		mitaLook = GetComponent<MitaLook>();
	}

	public void IKOff(Type type)
	{
		switch (type)
		{
		case Type.All:
			fbb.enabled = false;
			fbbFunctions.enabled = false;
			grounder.enabled = false;
			lookAt.enabled = false;
			laikFunctions.enabled = false;
			break;
		case Type.Body:
			fbb.enabled = false;
			grounder.enabled = false;
			fbbFunctions.enabled = false;
			break;
		case Type.Head:
			lookAt.enabled = false;
			laikFunctions.enabled = false;
			break;
		}
	}

	public void IKOn(Type type)
	{
		switch (type)
		{
		case Type.All:
			fbb.enabled = true;
			fbbFunctions.enabled = true;
			grounder.enabled = true;
			lookAt.enabled = true;
			laikFunctions.enabled = true;
			break;
		case Type.Body:
			fbb.enabled = true;
			fbbFunctions.enabled = true;
			grounder.enabled = true;
			break;
		case Type.Head:
			lookAt.enabled = true;
			laikFunctions.enabled = true;
			break;
		}
	}

	public void ToggleAllIK(bool enable)
	{
		fbb.enabled = enable;
		fbbFunctions.enabled = enable;
		grounder.enabled = enable;
		lookAt.enabled = enable;
		laikFunctions.enabled = enable;
	}
}
