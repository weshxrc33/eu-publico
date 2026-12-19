// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GroupAnimData : CSVBaseData // TypeDefIndex: 11358
{

	// Fields
	public uint iID; // 0x10
	public uint sortId; // 0x14
	public ResourceID AnimationResIDMale; // 0x18
	public ResourceID ArriveAnimMaleIdle; // 0x1C
	public ResourceID AnimationResIDFemale; // 0x20
	public ResourceID ArriveAnimFemaleIdle; // 0x24
	public ResourceID CameraAnimationResIDMale; // 0x28
	public ResourceID CameraAnimationResIDFemale; // 0x2C
	public ResourceID VFXMaleIngame; // 0x30
	public ResourceID VFXMaleSystem; // 0x34
	public ResourceID VFXFemaleIngame; // 0x38
	public ResourceID VFXFemaleSystem; // 0x3C
	public ResourceID SFXResourceId; // 0x40
	public ESourceType sourceTypeKey; // 0x44
	public float AnimDuration; // 0x48
	public bool IsConfigAnimationRotation2; // 0x4C
	public bool IsConfigAnimationRotation3; // 0x4D
	public bool IsConfigAnimationRotation4; // 0x4E
	public Vector3 AnimationRotation2; // 0x50
	public Vector3 AnimationRotation3; // 0x5C
	public Vector3 AnimationRotation4; // 0x68
	public bool HideMvpBG; // 0x74
	public bool GroupAnimBGTag; // 0x75

	// Methods

	// RVA: 0x46354CC Offset: 0x46354CC VA: 0x46354CC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4635528 Offset: 0x4635528 VA: 0x4635528 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4635B50 Offset: 0x4635B50 VA: 0x4635B50
	public bool TryGetAnimationRotationByPosId(int posId, out Vector3 v3) { }

	// RVA: 0x4635C7C Offset: 0x4635C7C VA: 0x4635C7C
	public void .ctor() { }

	// RVA: 0x4635D3C Offset: 0x4635D3C VA: 0x4635D3C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4635D88 Offset: 0x4635D88 VA: 0x4635D88
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
