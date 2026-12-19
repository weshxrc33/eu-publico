// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GuardianChatSetting : IMessage // TypeDefIndex: 6899
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] age_group_whitelist; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] uid_whitelist; // 0x18
	[ProtoMember(3)]
	public bool uid_whitelist_enable; // 0x20

	// Methods

	// RVA: 0x3A892E0 Offset: 0x3A892E0 VA: 0x3A892E0
	public void .ctor() { }

	// RVA: 0x3A892E8 Offset: 0x3A892E8 VA: 0x3A892E8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
