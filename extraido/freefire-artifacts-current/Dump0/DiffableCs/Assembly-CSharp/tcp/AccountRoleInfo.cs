// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class AccountRoleInfo : IMessage // TypeDefIndex: 1563
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint role; // 0x18
	[ProtoMember(3)]
	public List<AccountRoleExtraInfo> role_extra_infos; // 0x20

	// Methods

	// RVA: 0x220014C Offset: 0x220014C VA: 0x220014C
	public void .ctor() { }

	// RVA: 0x22001D8 Offset: 0x22001D8 VA: 0x22001D8 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
