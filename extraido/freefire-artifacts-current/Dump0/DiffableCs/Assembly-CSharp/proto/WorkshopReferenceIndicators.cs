// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopReferenceIndicators // TypeDefIndex: 7126
{

	// Fields
	[ProtoMember(1)]
	public uint debugging_times; // 0x10
	[ProtoMember(2)]
	public uint block_count; // 0x14
	[ProtoMember(3)]
	public uint hud_count; // 0x18
	[ProtoMember(4)]
	public uint hud_widget_count; // 0x1C
	[ProtoMember(5)]
	public uint custom_resource_type; // 0x20
	[ProtoMember(6)]
	public uint custom_resource_count; // 0x24
	[ProtoMember(7, IsPacked = true)]
	public uint[] feature_id_list; // 0x28
	[ProtoMember(8, IsPacked = true)]
	public uint[] mod_id_list; // 0x30
	[ProtoMember(9)]
	public uint edit_time; // 0x38
	[ProtoMember(10, IsPacked = true)]
	public uint[] used_customized_resource_types; // 0x40
	[ProtoMember(11)]
	public uint particles_item_cnt; // 0x48
	[ProtoMember(12)]
	public uint user_block_count; // 0x4C
	[ProtoMember(13)]
	public uint plot_cnt; // 0x50
	[ProtoMember(14)]
	public uint dialogue_cnt; // 0x54
	[ProtoMember(15)]
	public uint client_block_script_cnt; // 0x58
	[ProtoMember(16)]
	public uint gs_block_script_cnt; // 0x5C
	[ProtoMember(17)]
	public uint client_block_cnt; // 0x60
	[ProtoMember(18)]
	public bool name_edited; // 0x64
	[ProtoMember(19)]
	public bool desc_edited; // 0x65
	[ProtoMember(20)]
	public bool cover_edited; // 0x66
	[ProtoMember(21)]
	public ulong resource_total_size; // 0x68
	[ProtoMember(22)]
	public uint block_script_cnt_with_custom_event; // 0x70
	[ProtoMember(23)]
	public uint custom_event_cnt; // 0x74
	[ProtoMember(24)]
	public uint timeline_asset_cnt; // 0x78
	[ProtoMember(25, IsPacked = true)]
	public uint[] enabled_mod_ids; // 0x80
	[ProtoMember(26)]
	public uint data_storage_table_count; // 0x88

	// Methods

	// RVA: 0x3A8D2FC Offset: 0x3A8D2FC VA: 0x3A8D2FC
	public void .ctor() { }
}
