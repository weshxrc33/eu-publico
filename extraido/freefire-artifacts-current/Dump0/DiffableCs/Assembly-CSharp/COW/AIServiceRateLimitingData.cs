// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AIServiceRateLimitingData : CSVBaseData, IGetId // TypeDefIndex: 11233
{

	// Fields
	public string Key; // 0x10
	public int RuleID; // 0x18
	public uint NO; // 0x1C

	// Methods

	// RVA: 0x43E274C Offset: 0x43E274C VA: 0x43E274C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43E27A8 Offset: 0x43E27A8 VA: 0x43E27A8 Slot: 14
	public uint GetId() { }

	// RVA: 0x43E2800 Offset: 0x43E2800 VA: 0x43E2800 Slot: 7
	public override uint GetUIntKey() { }

	// RVA: 0x43E2858 Offset: 0x43E2858 VA: 0x43E2858 Slot: 6
	public override int GetIntKey() { }

	// RVA: 0x43E28B0 Offset: 0x43E28B0 VA: 0x43E28B0 Slot: 12
	public override void DeserializeData(MutableStringBinaryReader bR) { }

	// RVA: 0x43E297C Offset: 0x43E297C VA: 0x43E297C
	public void .ctor() { }

	// RVA: 0x43E2A04 Offset: 0x43E2A04 VA: 0x43E2A04
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43E2A50 Offset: 0x43E2A50 VA: 0x43E2A50
	public uint <>iFixBaseProxy_GetUIntKey() { }

	// RVA: 0x43E2A58 Offset: 0x43E2A58 VA: 0x43E2A58
	public int <>iFixBaseProxy_GetIntKey() { }

	// RVA: 0x43E2A60 Offset: 0x43E2A60 VA: 0x43E2A60
	public void <>iFixBaseProxy_DeserializeData(MutableStringBinaryReader P0) { }
}
