// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PCInGameFlagSettingData : CSVBaseData, IGetId // TypeDefIndex: 11759
{

	// Fields
	public Vector3 CenterPoint; // 0x10
	public float Radius; // 0x1C
	public float DeltaAngle; // 0x20
	public float StartAngle; // 0x24
	public uint mapid; // 0x28

	// Methods

	// RVA: 0x4DEDF30 Offset: 0x4DEDF30 VA: 0x4DEDF30 Slot: 14
	public uint GetId() { }

	// RVA: 0x4DEDF88 Offset: 0x4DEDF88 VA: 0x4DEDF88 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4DEDFE0 Offset: 0x4DEDFE0 VA: 0x4DEDFE0 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4DEE038 Offset: 0x4DEE038 VA: 0x4DEE038 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4DEE12C Offset: 0x4DEE12C VA: 0x4DEE12C
	public void .ctor() { }

	// RVA: 0x4DEE1B4 Offset: 0x4DEE1B4 VA: 0x4DEE1B4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4DEE1BC Offset: 0x4DEE1BC VA: 0x4DEE1BC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4DEE1C4 Offset: 0x4DEE1C4 VA: 0x4DEE1C4
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
