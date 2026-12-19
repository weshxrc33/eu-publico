// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BuddySkillSettingDesc : IMessage // TypeDefIndex: 10362
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[ProtoMember(2)]
	public bool is_open; // 0x18

	// Methods

	// RVA: 0x3EBD128 Offset: 0x3EBD128 VA: 0x3EBD128
	public void .ctor() { }

	// RVA: 0x3EBD18C Offset: 0x3EBD18C VA: 0x3EBD18C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
