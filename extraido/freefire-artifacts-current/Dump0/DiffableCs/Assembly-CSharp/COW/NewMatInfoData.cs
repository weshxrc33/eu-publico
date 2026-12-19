// Dll : Assembly-CSharp.dll
// Namespace: COW
public class NewMatInfoData : CSVBaseData, IGetId // TypeDefIndex: 11706
{

	// Fields
	public uint NewMatType; // 0x10
	public string NewMatDesc; // 0x18
	public ResourceID NewMatIcon; // 0x20

	// Methods

	// RVA: 0x4DDE1DC Offset: 0x4DDE1DC VA: 0x4DDE1DC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4DDE238 Offset: 0x4DDE238 VA: 0x4DDE238 Slot: 14
	public uint GetId() { }

	// RVA: 0x4DDE290 Offset: 0x4DDE290 VA: 0x4DDE290 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4DDE470 Offset: 0x4DDE470 VA: 0x4DDE470
	public void .ctor() { }

	// RVA: 0x4DDE4F8 Offset: 0x4DDE4F8 VA: 0x4DDE4F8
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4DDE544 Offset: 0x4DDE544 VA: 0x4DDE544
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
