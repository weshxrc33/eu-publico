// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MailBindBlacklistData : CSVBaseData, IGetId // TypeDefIndex: 11661
{

	// Fields
	public string Content; // 0x10
	public uint ID; // 0x18

	// Methods

	// RVA: 0x4CB992C Offset: 0x4CB992C VA: 0x4CB992C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4CB9988 Offset: 0x4CB9988 VA: 0x4CB9988 Slot: 14
	public uint GetId() { }

	// RVA: 0x4CB99E0 Offset: 0x4CB99E0 VA: 0x4CB99E0 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x4CB9A38 Offset: 0x4CB9A38 VA: 0x4CB9A38 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x4CB9A90 Offset: 0x4CB9A90 VA: 0x4CB9A90 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x4CB9B38 Offset: 0x4CB9B38 VA: 0x4CB9B38
	public void .ctor() { }

	// RVA: 0x4CB9BC0 Offset: 0x4CB9BC0 VA: 0x4CB9BC0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4CB9C0C Offset: 0x4CB9C0C VA: 0x4CB9C0C
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x4CB9C14 Offset: 0x4CB9C14 VA: 0x4CB9C14
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x4CB9C1C Offset: 0x4CB9C1C VA: 0x4CB9C1C
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
