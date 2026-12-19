// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ClanMsgContent // TypeDefIndex: 1680
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] msg_params; // 0x18

	// Methods

	// RVA: 0x2201ACC Offset: 0x2201ACC VA: 0x2201ACC
	public void .ctor() { }
}
