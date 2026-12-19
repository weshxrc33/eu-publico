// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PVEDifficultyAttributeConfigData : CSVBaseData // TypeDefIndex: 11808
{

	// Fields
	public uint AttrId; // 0x10
	public uint AttrGroup; // 0x14
	public string Name; // 0x18
	private string m_DescKey; // 0x20
	private string[] m_DescKeyParams; // 0x28

	// Properties
	public string LocDesc { get; }

	// Methods

	// RVA: 0x4F2F244 Offset: 0x4F2F244 VA: 0x4F2F244
	public string get_LocDesc() { }

	// RVA: 0x4F2F2D4 Offset: 0x4F2F2D4 VA: 0x4F2F2D4 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4F2F330 Offset: 0x4F2F330 VA: 0x4F2F330 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4F2F514 Offset: 0x4F2F514 VA: 0x4F2F514
	public void .ctor() { }

	// RVA: 0x4F2F59C Offset: 0x4F2F59C VA: 0x4F2F59C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4F2F5E8 Offset: 0x4F2F5E8 VA: 0x4F2F5E8
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
