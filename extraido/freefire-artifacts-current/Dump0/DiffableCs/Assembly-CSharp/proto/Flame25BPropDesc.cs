// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Flame25BPropDesc // TypeDefIndex: 11026
{

	// Fields
	[ProtoMember(1)]
	public uint prop_id; // 0x10
	[ProtoMember(2)]
	public uint br_point; // 0x14
	[ProtoMember(3)]
	public uint cs_point; // 0x18
	[ProtoMember(4)]
	public uint br_rank_point; // 0x1C
	[ProtoMember(5)]
	public uint cs_rank_point; // 0x20
	[ProtoMember(6)]
	public uint min_value; // 0x24
	[ProtoMember(7)]
	public uint default_game_mode; // 0x28
	[ProtoMember(8)]
	[DefaultValue("")]
	public string prop_name_key; // 0x30
	[ProtoMember(9)]
	public uint show_type; // 0x38
	[ProtoMember(10)]
	public bool is_mul_value; // 0x3C
	[ProtoMember(11)]
	public bool is_need_record; // 0x3D
	[ProtoMember(12)]
	public uint cs_peak_point; // 0x40

	// Methods

	// RVA: 0x40B02A8 Offset: 0x40B02A8 VA: 0x40B02A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum ShowType // TypeDefIndex: 11025
{

	// Fields
	public int value__; // 0x0
	public const Flame25BPropDesc.ShowType ShowTypeNone = 0;
	public const Flame25BPropDesc.ShowType ShowTypeSolo = 1;
	public const Flame25BPropDesc.ShowType ShowTypeGroup = 2;
}
