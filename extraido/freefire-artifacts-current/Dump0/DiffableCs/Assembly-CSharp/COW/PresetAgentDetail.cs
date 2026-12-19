// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PresetAgentDetail : CSVBaseData, IGetId // TypeDefIndex: 11796
{

	// Fields
	public string Lang; // 0x10
	public string CDN; // 0x18
	public string Key; // 0x20
	public uint AudioType; // 0x28
	public uint Id; // 0x2C
	public uint Type; // 0x30
	public uint AvatarId; // 0x34

	// Methods

	// RVA: 0x4F2C964 Offset: 0x4F2C964 VA: 0x4F2C964 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F2C9C0 Offset: 0x4F2C9C0 VA: 0x4F2C9C0 Slot: 14
	public uint GetId() { }

	// RVA: 0x4F2CA18 Offset: 0x4F2CA18 VA: 0x4F2CA18 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4F2CA70 Offset: 0x4F2CA70 VA: 0x4F2CA70 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4F2CAC8 Offset: 0x4F2CAC8 VA: 0x4F2CAC8 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4F2CC28 Offset: 0x4F2CC28 VA: 0x4F2CC28
	public void .ctor() { }

	// RVA: 0x4F2CCB0 Offset: 0x4F2CCB0 VA: 0x4F2CCB0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F2CCFC Offset: 0x4F2CCFC VA: 0x4F2CCFC
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4F2CD04 Offset: 0x4F2CD04 VA: 0x4F2CD04
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4F2CD0C Offset: 0x4F2CD0C VA: 0x4F2CD0C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
