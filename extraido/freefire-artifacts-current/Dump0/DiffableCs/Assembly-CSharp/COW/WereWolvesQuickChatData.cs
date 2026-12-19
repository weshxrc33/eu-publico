// Dll : Assembly-CSharp.dll
// Namespace: COW
public class WereWolvesQuickChatData : CSVBaseData, IGetId // TypeDefIndex: 12063
{

	// Fields
	public uint Id; // 0x10
	public string ChatVis; // 0x18
	public string ChatFormat; // 0x20
	public bool HasTarget; // 0x28

	// Methods

	// RVA: 0x51A6874 Offset: 0x51A6874 VA: 0x51A6874 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x51A68D0 Offset: 0x51A68D0 VA: 0x51A68D0 Slot: 14
	public uint GetId() { }

	// RVA: 0x51A6928 Offset: 0x51A6928 VA: 0x51A6928 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x51A6AD0 Offset: 0x51A6AD0 VA: 0x51A6AD0
	public string GetChatString(HMGPJFPFGNN playerId) { }

	// RVA: 0x51A6D94 Offset: 0x51A6D94 VA: 0x51A6D94
	public void .ctor() { }

	// RVA: 0x51A6E1C Offset: 0x51A6E1C VA: 0x51A6E1C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x51A6E68 Offset: 0x51A6E68 VA: 0x51A6E68
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
