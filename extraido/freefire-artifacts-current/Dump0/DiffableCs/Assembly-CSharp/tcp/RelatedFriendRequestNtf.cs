// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RelatedFriendRequestNtf // TypeDefIndex: 1745
{

	// Fields
	[ProtoMember(1)]
	public ulong friend_id; // 0x10
	[ProtoMember(2)]
	public long request_time; // 0x18
	[ProtoMember(3)]
	public uint relation_type; // 0x20
	[ProtoMember(4)]
	public bool is_create; // 0x24

	// Methods

	// RVA: 0x2202344 Offset: 0x2202344 VA: 0x2202344
	public void .ctor() { }
}
