using System.Collections;
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
[RequireComponent(typeof(InteractManager))]
public class ItemPickup : MonoBehaviour, EInteract
{
	public float pickUpTime = 1f;

	public string itemID;

	public Vector3 posOffset = new Vector3(-4.1E-05f, 0.00061f, -0.0003f);

	public Quaternion rotOffset = new Quaternion(0f, 0f, 288f, 1f);

	public DialogueTree dialogue;

	public AudioClip[] clip;

	private KiriInventory inventory;

	private Animator kiriAnimator;

	private Transform itemBone;

	private FBBIKFunctions hand;

	private InteractManager manager;

	private void Start()
	{
		manager = GetComponentInParent<InteractManager>();
	}

	public void EInteract()
	{
		base.gameObject.layer = 0;
		inventory = PlayerManager.instance.GetComponentInChildren<KiriInventory>();
		kiriAnimator = PlayerManager.instance.GetComponentInChildren<Animator>();
		hand = PlayerManager.instance.IK.GetComponent<FBBIKFunctions>();
		itemBone = PlayerManager.instance.IK.itemR;
		manager.ToggleInteractive(enable: false);
		StartCoroutine(AcquireItem());
	}

	private IEnumerator AcquireItem()
	{
		hand.SetRightHandTarget(base.transform);
		kiriAnimator.SetTrigger("Grab");
		if (dialogue != null)
		{
			dialogue.StartDialogue();
		}
		yield return new WaitForSeconds(pickUpTime / 2f);
		GetComponent<AudioSource>().PlayOneShot(clip[Random.Range(0, clip.Length)]);
		Rigidbody component = GetComponent<Rigidbody>();
		if (component != null)
		{
			component.isKinematic = true;
		}
		Collider component2 = GetComponent<Collider>();
		if (component2 != null)
		{
			component2.enabled = false;
		}
		base.transform.SetParent(itemBone);
		float t = 0f;
		while (t <= pickUpTime / 2f)
		{
			base.transform.localPosition = Vector3.zero + posOffset;
			base.transform.localRotation = Quaternion.identity * rotOffset;
			t += Time.deltaTime;
			yield return null;
		}
		manager.DestroyInteractive();
		hand.ClearRightHandTarget();
		inventory.AddItem(itemID);
		Object.Destroy(base.gameObject);
	}
}
