// Dll : Assembly-CSharp.dll
// Namespace: COW
public class RoomRuleShareCardData // TypeDefIndex: 26981
{

	// Fields
	public ERoomRuleShareType ShareType; // 0x10
	public ulong RoomId; // 0x18
	public ulong CreatorId; // 0x20
	public string RoomName; // 0x28
	public string PresetName; // 0x30
	public string RoomLink; // 0x38
	public string PresetShareCode; // 0x40
	public readonly List<RoomPresetTag> Tags; // 0x48
	public RoomRuleSnapshot Rules; // 0x50

	// Methods

	// RVA: 0x4CCE0FC Offset: 0x4CCE0FC VA: 0x4CCE0FC
	public void .ctor() { }
}
