// Dll : Assembly-CSharp.dll
// Namespace: COW
public class SettingHint : CSVBaseData, IGetId // TypeDefIndex: 11878
{

	// Fields
	public string ClientVersion; // 0x10
	public string OffRegion; // 0x18
	public uint HintType; // 0x20
	public uint Id; // 0x24
	public bool ShowEntranceHint; // 0x28
	public bool IsMaxOnly; // 0x29

	// Methods

	// RVA: 0x501398C Offset: 0x501398C VA: 0x501398C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50139E8 Offset: 0x50139E8 VA: 0x50139E8 Slot: 14
	public uint GetId() { }

	// RVA: 0x5013A40 Offset: 0x5013A40 VA: 0x5013A40 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x5013A98 Offset: 0x5013A98 VA: 0x5013A98 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x5013AF0 Offset: 0x5013AF0 VA: 0x5013AF0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5013C20 Offset: 0x5013C20 VA: 0x5013C20
	public void .ctor() { }

	// RVA: 0x5013CA8 Offset: 0x5013CA8 VA: 0x5013CA8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5013CF4 Offset: 0x5013CF4 VA: 0x5013CF4
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x5013CFC Offset: 0x5013CFC VA: 0x5013CFC
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x5013D04 Offset: 0x5013D04 VA: 0x5013D04
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
