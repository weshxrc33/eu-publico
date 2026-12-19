// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomCheckWorkshopMapVersionsNtf // TypeDefIndex: 2215
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public ulong[] outdated_member_ids; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] outdated_spectator_ids; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string workshop_code; // 0x20
	[ProtoMember(4)]
	public long latest_update_time; // 0x28

	// Methods

	// RVA: 0x220E288 Offset: 0x220E288 VA: 0x220E288
	public void .ctor() { }
}
