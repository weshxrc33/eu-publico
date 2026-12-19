// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSFriendInviteReq // TypeDefIndex: 8118
{

	// Fields
	[ProtoMember(1)]
	public ulong inviter_id; // 0x10
	[ProtoMember(2)]
	public uint activity_id; // 0x18
	[ProtoMember(3)]
	public bool is_friend; // 0x1C
	[ProtoMember(4)]
	public uint sub_type; // 0x20

	// Methods

	// RVA: 0x3BA7228 Offset: 0x3BA7228 VA: 0x3BA7228
	public void .ctor() { }
}
