// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ShowDoubleEmoteNtf // TypeDefIndex: 1857
{

	// Fields
	[ProtoMember(1)]
	public uint emote_id; // 0x10
	[ProtoMember(2)]
	public ulong inviter_id; // 0x18
	[ProtoMember(4)]
	public EGroup.DoubleEmoteBehavior behavior; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public ulong[] invitee_ids; // 0x28

	// Methods

	// RVA: 0x2208EB8 Offset: 0x2208EB8 VA: 0x2208EB8
	public void .ctor() { }
}
