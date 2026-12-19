// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WorkshopLikeRateDescData : CSVBaseData, IGetId // TypeDefIndex: 12102
{

	// Fields
	public string Key; // 0x10
	public uint id; // 0x18
	public float MaxLikeRate; // 0x1C
	public float MinLikeRate; // 0x20

	// Methods

	// RVA: 0x53388D0 Offset: 0x53388D0 VA: 0x53388D0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x533892C Offset: 0x533892C VA: 0x533892C Slot: 14
	public uint GetId() { }

	// RVA: 0x5338984 Offset: 0x5338984 VA: 0x5338984 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x53389DC Offset: 0x53389DC VA: 0x53389DC Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x5338A34 Offset: 0x5338A34 VA: 0x5338A34 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x5338B1C Offset: 0x5338B1C VA: 0x5338B1C
	public void .ctor() { }

	// RVA: 0x5338BA4 Offset: 0x5338BA4 VA: 0x5338BA4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x5338BF0 Offset: 0x5338BF0 VA: 0x5338BF0
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x5338BF8 Offset: 0x5338BF8 VA: 0x5338BF8
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x5338C00 Offset: 0x5338C00 VA: 0x5338C00
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
