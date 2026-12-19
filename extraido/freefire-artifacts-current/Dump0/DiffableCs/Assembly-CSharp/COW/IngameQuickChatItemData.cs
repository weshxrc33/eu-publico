// Dll : Assembly-CSharp.dll
// Namespace: COW
public class IngameQuickChatItemData : CSVBaseData // TypeDefIndex: 11580
{

	// Fields
	public uint GroupId; // 0x10
	public string GroupName; // 0x18
	public uint ItemID; // 0x20
	public uint SortId; // 0x24
	public ulong ShowTime; // 0x28
	public ulong StopShowTime; // 0x30
	public ulong StartTime; // 0x38
	public ulong EndTime; // 0x40
	public string GoPosIcon; // 0x48
	public uint GoPos; // 0x50
	public string SubGoPos; // 0x58
	public uint GroupSortId; // 0x60
	public ResourceID GroupResID; // 0x64
	public EQuickChatPriority ItemPriority; // 0x68
	public int ItemQualityPriority; // 0x6C

	// Methods

	// RVA: 0x4B3C338 Offset: 0x4B3C338 VA: 0x4B3C338
	public static IngameQuickChatItemData op_Implicit(InGameQuickChatItemDesc desc) { }

	// RVA: 0x4B3EDD8 Offset: 0x4B3EDD8 VA: 0x4B3EDD8 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4B3EE34 Offset: 0x4B3EE34 VA: 0x4B3EE34 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4B3ED38 Offset: 0x4B3ED38 VA: 0x4B3ED38
	public void .ctor() { }

	// RVA: 0x4B3EEC0 Offset: 0x4B3EEC0 VA: 0x4B3EEC0
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4B3EF0C Offset: 0x4B3EF0C VA: 0x4B3EF0C
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
