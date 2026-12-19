// Dll : Assembly-CSharp.dll
// Namespace: COW
[Serializable]
public class SparkPetStageBoxColliderSettings // TypeDefIndex: 19156
{

	// Fields
	[Header("Active State")]
	public Vector3 activeCenter; // 0x10
	public Vector3 activeSize; // 0x1C
	[Header("Dormant State")]
	public Vector3 dormantCenter; // 0x28
	public Vector3 dormantSize; // 0x34
	[Header("Extinguished State")]
	public Vector3 extinguishedCenter; // 0x40
	public Vector3 extinguishedSize; // 0x4C

	// Methods

	// RVA: 0x2A616C4 Offset: 0x2A616C4 VA: 0x2A616C4
	public Vector3 GetCenterByState(EFriend.SparkState sparkState) { }

	// RVA: 0x2A61768 Offset: 0x2A61768 VA: 0x2A61768
	public Vector3 GetSizeByState(EFriend.SparkState sparkState) { }

	// RVA: 0x2A6180C Offset: 0x2A6180C VA: 0x2A6180C
	public void .ctor() { }
}
