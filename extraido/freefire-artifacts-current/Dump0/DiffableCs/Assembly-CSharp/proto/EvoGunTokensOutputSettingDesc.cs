// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EvoGunTokensOutputSettingDesc // TypeDefIndex: 11149
{

	// Fields
	[ProtoMember(1)]
	public uint weapon_set; // 0x10
	[ProtoMember(2)]
	public uint output_id; // 0x14
	[ProtoMember(3)]
	public uint sort_id; // 0x18
	[ProtoMember(4)]
	public long start_time; // 0x20
	[ProtoMember(5)]
	public long end_time; // 0x28
	[ProtoMember(6)]
	public uint gos_pos; // 0x30
	[ProtoMember(7)]
	[DefaultValue("")]
	public string sub_gos_pos; // 0x38

	// Methods

	// RVA: 0x41B3754 Offset: 0x41B3754 VA: 0x41B3754
	public void .ctor() { }
}
