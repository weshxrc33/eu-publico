// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class GroupReservationShowAccept // TypeDefIndex: 1854
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public GroupReservationShowInfo info; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string reservation_code; // 0x20

	// Methods

	// RVA: 0x2208DE8 Offset: 0x2208DE8 VA: 0x2208DE8
	public void .ctor() { }
}
