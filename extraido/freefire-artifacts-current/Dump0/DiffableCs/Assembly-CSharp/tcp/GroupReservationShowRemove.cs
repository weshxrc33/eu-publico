// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupReservationShowRemove // TypeDefIndex: 1855
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public ulong target_account_id; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string reservation_code; // 0x20

	// Methods

	// RVA: 0x2208E4C Offset: 0x2208E4C VA: 0x2208E4C
	public void .ctor() { }
}
