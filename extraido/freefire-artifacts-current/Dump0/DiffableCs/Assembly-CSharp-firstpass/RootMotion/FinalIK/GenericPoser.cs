// Dll : Assembly-CSharp-firstpass.dll
// Namespace: RootMotion.FinalIK
public class GenericPoser : Poser // TypeDefIndex: 42071
{

	// Fields
	public GenericPoser.Map[] maps; // 0x58

	// Methods

	[ContextMenu("Auto-Mapping")]
	// RVA: 0x146A354 Offset: 0x146A354 VA: 0x146A354 Slot: 7
	public override void AutoMapping() { }

	// RVA: 0x146A804 Offset: 0x146A804 VA: 0x146A804 Slot: 9
	protected override void InitiatePoser() { }

	// RVA: 0x146A808 Offset: 0x146A808 VA: 0x146A808 Slot: 10
	protected override void UpdatePoser() { }

	// RVA: 0x146AA30 Offset: 0x146AA30 VA: 0x146AA30 Slot: 11
	protected override void FixPoserTransforms() { }

	// RVA: 0x146A77C Offset: 0x146A77C VA: 0x146A77C
	private void StoreDefaultState() { }

	// RVA: 0x146A658 Offset: 0x146A658 VA: 0x146A658
	private Transform GetTargetNamed(string tName, Transform[] array) { }

	// RVA: 0x146AB54 Offset: 0x146AB54 VA: 0x146AB54
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class Map // TypeDefIndex: 42070
{

	// Fields
	public Transform bone; // 0x10
	public Transform target; // 0x18
	private Vector3 defaultLocalPosition; // 0x20
	private Quaternion defaultLocalRotation; // 0x2C

	// Methods

	// RVA: 0x146A6F0 Offset: 0x146A6F0 VA: 0x146A6F0
	public void .ctor(Transform bone, Transform target) { }

	// RVA: 0x146AB04 Offset: 0x146AB04 VA: 0x146AB04
	public void StoreDefaultState() { }

	// RVA: 0x146AAB8 Offset: 0x146AAB8 VA: 0x146AAB8
	public void FixTransform() { }

	// RVA: 0x146A908 Offset: 0x146A908 VA: 0x146A908
	public void Update(float localRotationWeight, float localPositionWeight) { }
}
