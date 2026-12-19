// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ShowDoubleEmoteReq // TypeDefIndex: 1856
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public uint emote_id; // 0x18
	[ProtoMember(3)]
	public ulong inviter_id; // 0x20
	[ProtoMember(5)]
	public EGroup.DoubleEmoteBehavior behavior; // 0x28
	[ProtoMember(6, IsPacked = true)]
	public ulong[] invitee_ids; // 0x30

	// Methods

	// RVA: 0x2208EB0 Offset: 0x2208EB0 VA: 0x2208EB0
	public void .ctor() { }
}
