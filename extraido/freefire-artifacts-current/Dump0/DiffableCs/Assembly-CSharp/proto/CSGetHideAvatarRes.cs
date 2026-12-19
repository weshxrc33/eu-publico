// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetHideAvatarRes : IMessage // TypeDefIndex: 8062
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] avatar_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] ip_expired_avatar_id; // 0x18

	// Methods

	// RVA: 0x3BA55BC Offset: 0x3BA55BC VA: 0x3BA55BC
	public void .ctor() { }

	// RVA: 0x3BA55C4 Offset: 0x3BA55C4 VA: 0x3BA55C4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
