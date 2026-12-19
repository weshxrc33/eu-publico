// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TeamConfigData : CSVBaseData, IGetId // TypeDefIndex: 11930
{

	// Fields
	public uint TeamID; // 0x10
	public uint Count; // 0x14
	public string TitleKey; // 0x18
	public uint[] PrivilegeID; // 0x20
	public uint Order; // 0x28

	// Methods

	// RVA: 0x50D0EE4 Offset: 0x50D0EE4 VA: 0x50D0EE4 Slot: 14
	public uint GetId() { }

	// RVA: 0x50D0F3C Offset: 0x50D0F3C VA: 0x50D0F3C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x50D0F98 Offset: 0x50D0F98 VA: 0x50D0F98 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x50D1174 Offset: 0x50D1174 VA: 0x50D1174
	public void .ctor() { }

	// RVA: 0x50D11FC Offset: 0x50D11FC VA: 0x50D11FC
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x50D1248 Offset: 0x50D1248 VA: 0x50D1248
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
