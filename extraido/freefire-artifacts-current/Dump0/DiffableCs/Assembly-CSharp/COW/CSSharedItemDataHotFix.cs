// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CSSharedItemDataHotFix : CSSharedItemData // TypeDefIndex: 11411
{

	// Fields
	private byte configSubType; // 0x25
	private string configEndTime; // 0x28

	// Methods

	// RVA: 0x475E9E4 Offset: 0x475E9E4 VA: 0x475E9E4
	public uint GetId() { }

	// RVA: 0x475EA3C Offset: 0x475EA3C VA: 0x475EA3C Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x475EA98 Offset: 0x475EA98 VA: 0x475EA98 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x475EF74 Offset: 0x475EF74 VA: 0x475EF74 Slot: 5
	public override bool AfterParseData() { }

	// RVA: 0x475F04C Offset: 0x475F04C VA: 0x475F04C
	public void .ctor() { }

	// RVA: 0x475F15C Offset: 0x475F15C VA: 0x475F15C
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x475F214 Offset: 0x475F214 VA: 0x475F214
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }

	// RVA: 0x475F218 Offset: 0x475F218 VA: 0x475F218
	public bool <>iFixBaseProxy_AfterParseData() { }
}
