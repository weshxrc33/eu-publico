// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
public class UniversalPoser : Poser // TypeDefIndex: 42074
{

	// Fields
	[Tooltip("Choose 2 axes of a finger bone. For example 1 pointing towards the next finger and 2 pointing up. Select a finger bone in the InteractionTarget hierarchy and see which local axis points towards the next bone and which local axis points up and set targetAxis1 and targetAxis2 accordingly. Then select a finger in this poser's hierarchy and do the same for axis1 and axis2.")]
	public Vector3 targetAxis1; // 0x58
	[Tooltip("Choose 2 axes of a finger bone. For example 1 pointing towards the next finger and 2 pointing up. Select a finger bone in the InteractionTarget hierarchy and see which local axis points towards the next bone and which local axis points up and set targetAxis1 and targetAxis2 accordingly. Then select a finger in this poser's hierarchy and do the same for axis1 and axis2.")]
	public Vector3 targetAxis2; // 0x64
	[Tooltip("Choose 2 axes of a finger bone. For example 1 pointing towards the next finger and 2 pointing up. Select a finger bone in the InteractionTarget hierarchy and see which local axis points towards the next bone and which local axis points up and set targetAxis1 and targetAxis2 accordingly. Then select a finger in this poser's hierarchy and do the same for axis1 and axis2.")]
	public Vector3 axis1; // 0x70
	[Tooltip("Choose 2 axes of a finger bone. For example 1 pointing towards the next finger and 2 pointing up. Select a finger bone in the InteractionTarget hierarchy and see which local axis points towards the next bone and which local axis points up and set targetAxis1 and targetAxis2 accordingly. Then select a finger in this poser's hierarchy and do the same for axis1 and axis2.")]
	public Vector3 axis2; // 0x7C
	[Tooltip("List of bones must match InteractionTarget's list of bones in both array size and hierarchy.")]
	public UniversalPoser.Map[] bones; // 0x88

	// Methods

	// RVA: 0x146AC98 Offset: 0x146AC98 VA: 0x146AC98 Slot: 7
	public override void AutoMapping() { }

	// RVA: 0x146AC9C Offset: 0x146AC9C VA: 0x146AC9C Slot: 8
	public override void AutoMapping(Transform[] bones) { }

	// RVA: 0x146AE2C Offset: 0x146AE2C VA: 0x146AE2C Slot: 9
	protected override void InitiatePoser() { }

	// RVA: 0x146AE30 Offset: 0x146AE30 VA: 0x146AE30 Slot: 10
	protected override void UpdatePoser() { }

	// RVA: 0x146B21C Offset: 0x146B21C VA: 0x146B21C Slot: 11
	protected override void FixPoserTransforms() { }

	// RVA: 0x146ADA4 Offset: 0x146ADA4 VA: 0x146ADA4
	private void StoreDefaultState() { }

	// RVA: 0x146B340 Offset: 0x146B340 VA: 0x146B340
	private Transform GetTargetNamed(string tName, Transform[] array) { }

	// RVA: 0x146B3D8 Offset: 0x146B3D8 VA: 0x146B3D8
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class Map // TypeDefIndex: 42073
{

	// Fields
	public Transform bone; // 0x10
	[HideInInspector]
	public Transform target; // 0x18
	private Vector3 defaultLocalPosition; // 0x20
	private Quaternion defaultLocalRotation; // 0x2C

	// Methods

	// RVA: 0x146B3E8 Offset: 0x146B3E8 VA: 0x146B3E8
	public void .ctor(Transform bone, Transform target) { }

	// RVA: 0x146B2F0 Offset: 0x146B2F0 VA: 0x146B2F0
	public void StoreDefaultState() { }

	// RVA: 0x146B2A4 Offset: 0x146B2A4 VA: 0x146B2A4
	public void FixTransform() { }

	// RVA: 0x146AF58 Offset: 0x146AF58 VA: 0x146AF58
	public void Update(float localRotationWeight, float localPositionWeight, Vector3 targetAxis1, Vector3 targetAxis2, Vector3 axis1, Vector3 axis2) { }
}
