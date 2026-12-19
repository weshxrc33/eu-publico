// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RoomPlayerPresetInfo // TypeDefIndex: 2137
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nick_name; // 0x18
	[ProtoMember(3)]
	public ulong group_id; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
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

	// RVA: 0x220D15C Offset: 0x220D15C VA: 0x220D15C
	public void .ctor() { }
}
