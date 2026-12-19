// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FriendAliasInfo : IMessage // TypeDefIndex: 6753
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string alias; // 0x18

	// Methods

	// RVA: 0x3A86224 Offset: 0x3A86224 VA: 0x3A86224
	public void .ctor() { }

	// RVA: 0x3A86288 Offset: 0x3A86288 VA: 0x3A86288 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
