// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SeventhBFriendInfo // TypeDefIndex: 7304
{

	// Fields
	[ProtoMember(1)]
	public ulong friend_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string friend_name; // 0x18
	[ProtoMember(3)]
	public List<SeventhBPos> pos; // 0x20

	// Methods

	// RVA: 0x3A901FC Offset: 0x3A901FC VA: 0x3A901FC
	public void .ctor() { }
}
