// Dll : Assembly-CSharp.dll
// Namespace: 
public class NotifyData : CSVBaseData // TypeDefIndex: 26
{

	// Fields
	public string ID; // 0x10
	public string NotifyType; // 0x18
	public string NotifyContentString; // 0x20
	public string NotifyTypePic; // 0x28
	public uint Duration; // 0x30
	public uint CD; // 0x34

	// Methods

	// RVA: 0x153B8FC Offset: 0x153B8FC VA: 0x153B8FC Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x153B904 Offset: 0x153B904 VA: 0x153B904 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x153BAD0 Offset: 0x153BAD0 VA: 0x153BAD0
	public void .ctor() { }
}
