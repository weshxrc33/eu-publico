// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClanMsgContents // TypeDefIndex: 8021
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] msg_params; // 0x18

	// Methods

	// RVA: 0x3BA3F18 Offset: 0x3BA3F18 VA: 0x3BA3F18
	public void .ctor() { }
}
