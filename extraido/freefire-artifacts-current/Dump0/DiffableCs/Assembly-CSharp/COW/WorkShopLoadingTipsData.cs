// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkShopLoadingTipsData : CSVBaseData, IGetId // TypeDefIndex: 12103
{

	// Fields
	public string key; // 0x10
	public int weight; // 0x18
	public uint id; // 0x1C

	// Methods

	// RVA: 0x5338C08 Offset: 0x5338C08 VA: 0x5338C08 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x5338C64 Offset: 0x5338C64 VA: 0x5338C64 Slot: 14
	public uint GetId() { }

	// RVA: 0x5338CBC Offset: 0x5338CBC VA: 0x5338CBC Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x5338D14 Offset: 0x5338D14 VA: 0x5338D14 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x5338D6C Offset: 0x5338D6C VA: 0x5338D6C Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5338E38 Offset: 0x5338E38 VA: 0x5338E38
	public void .ctor() { }

	// RVA: 0x5338EC0 Offset: 0x5338EC0 VA: 0x5338EC0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5338F0C Offset: 0x5338F0C VA: 0x5338F0C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x5338F14 Offset: 0x5338F14 VA: 0x5338F14
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x5338F1C Offset: 0x5338F1C VA: 0x5338F1C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
