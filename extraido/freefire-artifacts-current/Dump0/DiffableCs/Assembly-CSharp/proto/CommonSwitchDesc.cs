// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CommonSwitchDesc // TypeDefIndex: 10863
{

	// Fields
	[ProtoMember(1)]
	public bool enable_without_waiting_island; // 0x10
	[ProtoMember(2)]
	public bool teammate_offline_auto_cancel; // 0x11
	[DefaultValue("")]
	[ProtoMember(3)]
	public string gin_emulator_decrypt_version; // 0x18
	[ProtoMember(4)]
	public bool gin_emulator_use_default; // 0x20
	[ProtoMember(5)]
	public bool in_ip_bind_ind_region; // 0x21
	[ProtoMember(6)]
	public uint tailor_fix_unlock_item_ratio; // 0x24
	[ProtoMember(7)]
	public bool gin_report_register_switch; // 0x28
	[ProtoMember(8)]
	public bool gin_report_register_block_switch; // 0x29
	[ProtoMember(9)]
	public bool enable_remove_match_reward; // 0x2A

	// Methods

	// RVA: 0x40A8894 Offset: 0x40A8894 VA: 0x40A8894
	public void .ctor() { }
}
