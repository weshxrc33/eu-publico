// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanMsgReply // TypeDefIndex: 8023
{

	// Fields
	[ProtoMember(1)]
	public uint emoji; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] repliers; // 0x18

	// Methods

	// RVA: 0x3BA3FAC Offset: 0x3BA3FAC VA: 0x3BA3FAC
	public void .ctor() { }
}
