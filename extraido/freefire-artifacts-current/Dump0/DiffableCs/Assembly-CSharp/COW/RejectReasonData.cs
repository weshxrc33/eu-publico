// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RejectReasonData : CSVBaseData, IGetId // TypeDefIndex: 11830
{

	// Fields
	public uint Index; // 0x10
	public string ShowKey; // 0x18
	public string RejectKey; // 0x20
	public uint IsOpen; // 0x28
	public uint IsTimeOut; // 0x2C
	public uint IsInGame; // 0x30

	// Methods

	// RVA: 0x4F34D44 Offset: 0x4F34D44 VA: 0x4F34D44 Slot: 14
	public uint GetId() { }

	// RVA: 0x4F34D9C Offset: 0x4F34D9C VA: 0x4F34D9C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F34FB0 Offset: 0x4F34FB0 VA: 0x4F34FB0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F3500C Offset: 0x4F3500C VA: 0x4F3500C
	public void .ctor() { }

	// RVA: 0x4F35094 Offset: 0x4F35094 VA: 0x4F35094
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x4F3509C Offset: 0x4F3509C VA: 0x4F3509C
	public string <>iFixBaseProxy_GetPrimaryKey() { }
}
