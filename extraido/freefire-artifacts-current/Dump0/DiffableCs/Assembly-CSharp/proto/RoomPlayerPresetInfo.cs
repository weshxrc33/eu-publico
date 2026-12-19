// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class RoomPlayerPresetInfo // TypeDefIndex: 6876
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nick_name; // 0x18
	[ProtoMember(3)]
	public ulong group_id; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string group_name; // 0x28
	[ProtoMember(5, IsPacked = true)]
	public uint[] skills; // 0x30
	[ProtoMember(6, IsPacked = true)]
	public uint[] pet_skills; // 0x38
	[ProtoMember(7, IsPacked = true)]
	public uint[] loadouts; // 0x40
	[ProtoMember(8)]
	public uint loadout_v2; // 0x48

	// Methods

	// RVA: 0x3A883A4 Offset: 0x3A883A4 VA: 0x3A883A4
	public void .ctor() { }
}
