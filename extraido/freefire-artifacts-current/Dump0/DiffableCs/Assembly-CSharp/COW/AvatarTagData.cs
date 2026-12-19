// Dll : Assembly-CSharp.dll
// Namespace: COW
public class AvatarTagData : CSVBaseData // TypeDefIndex: 11260
{

	// Fields
	private uint m_TagID; // 0x10
	private uint m_PreTagID; // 0x14
	private string m_Key; // 0x18
	private string m_TagColor; // 0x20
	private string m_Desc; // 0x28

	// Properties
	public uint TagID { get; }
	public uint PreTagID { get; }
	public string Key { get; }
	public string TagColor { get; }
	public string Decs { get; }

	// Methods

	// RVA: 0x43EE580 Offset: 0x43EE580 VA: 0x43EE580
	public uint get_TagID() { }

	// RVA: 0x43EE5D8 Offset: 0x43EE5D8 VA: 0x43EE5D8
	public uint get_PreTagID() { }

	// RVA: 0x43ECD88 Offset: 0x43ECD88 VA: 0x43ECD88
	public string get_Key() { }

	// RVA: 0x43ECDE0 Offset: 0x43ECDE0 VA: 0x43ECDE0
	public string get_TagColor() { }

	// RVA: 0x43EE630 Offset: 0x43EE630 VA: 0x43EE630
	public string get_Decs() { }

	// RVA: 0x43EE688 Offset: 0x43EE688 VA: 0x43EE688 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x43EE72C Offset: 0x43EE72C VA: 0x43EE72C Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x43EE92C Offset: 0x43EE92C VA: 0x43EE92C
	public void .ctor() { }

	// RVA: 0x43EE9B4 Offset: 0x43EE9B4 VA: 0x43EE9B4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x43EEA00 Offset: 0x43EEA00 VA: 0x43EEA00
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
