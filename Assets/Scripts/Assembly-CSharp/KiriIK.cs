using RootMotion.FinalIK;
using UnityEngine;

public class KiriIK : MonoBehaviour
{
	public enum Type
	{
		All = 0,
		Body = 1,
		Head = 2,
		ArmL = 3,
		ArmR = 4,
		HandL = 5,
		HandR = 6,
		LimbL = 7,
		LimbR = 8
	}

	public FBBIKFunctions fbbFunctions;

	public FullBodyBipedIK fbb;

	public GrounderFBBIK grounder;

	public LookAtIK lookAt;

	public LAIKFunctions laikFunctions;

	public FingerRig handL;

	public ArmIK armL;

	public FingerRig handR;

	public ArmIK armR;

	public Transform itemR;

	public Transform itemL;

	private void Awake()
	{
		fbbFunctions = GetComponent<FBBIKFunctions>();
		fbb = GetComponentInChildren<FullBodyBipedIK>();
		grounder = GetComponentInChildren<GrounderFBBIK>();
		lookAt = GetComponentInChildren<LookAtIK>();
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
			armL.enabled = false;
			handL.enabled = false;
			armR.enabled = false;
			handR.enabled = false;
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
		case Type.ArmL:
			armL.enabled = false;
			break;
		case Type.ArmR:
			armR.enabled = false;
			break;
		case Type.HandL:
			handL.enabled = false;
			break;
		case Type.HandR:
			handR.enabled = false;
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
			armL.enabled = true;
			handL.enabled = true;
			armR.enabled = true;
			handR.enabled = true;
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
		case Type.ArmL:
			armL.enabled = true;
			break;
		case Type.ArmR:
			armR.enabled = true;
			break;
		case Type.HandL:
			handL.enabled = true;
			break;
		case Type.HandR:
			handR.enabled = true;
			break;
		}
	}
}
