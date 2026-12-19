// Dll : Assembly-CSharp.dll
// Namespace: COW
public class BombModeConfigData : CSVBaseData // TypeDefIndex: 11296
{

	// Fields
	public uint BombPlantCastingTime; // 0x10
	public uint BombRemoveCastingTime; // 0x14
	public uint PliersRemoveCastingTime; // 0x18
	public uint PliersID; // 0x1C
	public uint BombAliveTimeAfterSettle; // 0x20
	public int[] RoundCountConfig; // 0x28
	public uint BombMatchMaxTime; // 0x30

	// Methods

	// RVA: 0x4513A48 Offset: 0x4513A48 VA: 0x4513A48 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4513AB8 Offset: 0x4513AB8 VA: 0x4513AB8 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4513CF8 Offset: 0x4513CF8 VA: 0x4513CF8
	public void .ctor() { }

	// RVA: 0x4513D80 Offset: 0x4513D80 VA: 0x4513D80
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4513DCC Offset: 0x4513DCC VA: 0x4513DCC
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
