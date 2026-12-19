// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ClanMsgReply // TypeDefIndex: 1681
{

	// Fields
	[ProtoMember(1)]
	public uint emoji; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] repliers; // 0x18

	// Methods

	// RVA: 0x2201AD4 Offset: 0x2201AD4 VA: 0x2201AD4
	public void .ctor() { }
}
