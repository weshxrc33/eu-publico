// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ChatStickerData : CSVBaseData // TypeDefIndex: 11308
{

	// Fields
	public uint ItemID; // 0x10
	public uint StickerID; // 0x14
	public ResourceID ResourceName; // 0x18
	public float RoomChatStickerPosY; // 0x1C
	public uint EmojiID; // 0x20
	public static uint TrainingStickerItemId; // 0x0
	public static uint BattleStickerItemId; // 0x4
	public static uint CabinWaitingStickerItemId; // 0x8

	// Methods

	// RVA: 0x45166A0 Offset: 0x45166A0 VA: 0x45166A0 Slot: 8
	public override string GetPrimaryKey() { }

	// RVA: 0x4516754 Offset: 0x4516754 VA: 0x4516754 Slot: 4
	public override void ParseData(long index, int fieldCount, string[] headers, string[] values) { }

	// RVA: 0x45169BC Offset: 0x45169BC VA: 0x45169BC
	public void .ctor() { }

	// RVA: 0x4516A44 Offset: 0x4516A44 VA: 0x4516A44
	private static void .cctor() { }

	// RVA: 0x4516AA4 Offset: 0x4516AA4 VA: 0x4516AA4
	public string <>iFixBaseProxy_GetPrimaryKey() { }

	// RVA: 0x4516AF0 Offset: 0x4516AF0 VA: 0x4516AF0
	public void <>iFixBaseProxy_ParseData(long P0, int P1, string[] P2, string[] P3) { }
}
