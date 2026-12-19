// Dll : Assembly-CSharp.dll
// Namespace: COW
public class InGameItemMarkData : CSVBaseData // TypeDefIndex: 11565
{

	// Fields
	public string LevelObjectType; // 0x10
	public string MarkNameKey; // 0x18
	public ResourceID MarkIconRes; // 0x20
	public string MarkIconResName; // 0x28
	public bool IfReserve; // 0x30
	public uint QucikChatId1; // 0x34
	public uint QucikChatId2; // 0x38
	public uint QucikChatId3; // 0x3C
	public uint QucikChatId4; // 0x40

	// Methods

	// RVA: 0x4B39630 Offset: 0x4B39630 VA: 0x4B39630 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4B39688 Offset: 0x4B39688 VA: 0x4B39688 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x4B3998C Offset: 0x4B3998C VA: 0x4B3998C
	public void .ctor() { }

	// RVA: 0x4B39A14 Offset: 0x4B39A14 VA: 0x4B39A14
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4B39A60 Offset: 0x4B39A60 VA: 0x4B39A60
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
