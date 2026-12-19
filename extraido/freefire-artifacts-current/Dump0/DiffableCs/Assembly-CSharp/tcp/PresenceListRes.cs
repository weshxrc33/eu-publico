// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class PresenceListRes // TypeDefIndex: 2055
{

	// Fields
	[ProtoMember(1)]
	public List<PresenceInfo> presences; // 0x10
	[ProtoMember(2)]
	public uint account_list_type; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public ulong[] offline_account_ids; // 0x20

	// Methods

	// RVA: 0x220BA5C Offset: 0x220BA5C VA: 0x220BA5C
	public void .ctor() { }
}
