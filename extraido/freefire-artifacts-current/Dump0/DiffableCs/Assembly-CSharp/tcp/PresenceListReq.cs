// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PresenceListReq // TypeDefIndex: 2054
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] account_ids; // 0x10
	[ProtoMember(2)]
	public uint account_list_type; // 0x18

	// Methods

	// RVA: 0x220BA54 Offset: 0x220BA54 VA: 0x220BA54
	public void .ctor() { }
}
