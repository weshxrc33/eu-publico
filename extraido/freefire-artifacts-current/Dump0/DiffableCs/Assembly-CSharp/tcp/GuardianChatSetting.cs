// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GuardianChatSetting : IMessage // TypeDefIndex: 2435
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] age_group_whitelist; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] uid_whitelist; // 0x18
	[ProtoMember(3)]
	public bool uid_whitelist_enable; // 0x20

	// Methods

	// RVA: 0x2317050 Offset: 0x2317050 VA: 0x2317050
	public void .ctor() { }

	// RVA: 0x2317058 Offset: 0x2317058 VA: 0x2317058 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
