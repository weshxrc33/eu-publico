// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomCheckAvailableMapsNtf // TypeDefIndex: 2149
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] invalid_map_member_ids; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] invalid_map_spectator_ids; // 0x18

	// Methods

	// RVA: 0x220D330 Offset: 0x220D330 VA: 0x220D330
	public void .ctor() { }
}
