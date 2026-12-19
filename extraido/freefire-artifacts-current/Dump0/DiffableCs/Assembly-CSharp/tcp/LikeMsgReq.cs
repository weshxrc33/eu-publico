// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class LikeMsgReq // TypeDefIndex: 1648
{

	// Fields
	[ProtoMember(1)]
	public ulong sender_id; // 0x10
	[ProtoMember(2)]
	public List<LikeMsg> like_list; // 0x18

	// Methods

	// RVA: 0x22012D4 Offset: 0x22012D4 VA: 0x22012D4
	public void .ctor() { }
}
