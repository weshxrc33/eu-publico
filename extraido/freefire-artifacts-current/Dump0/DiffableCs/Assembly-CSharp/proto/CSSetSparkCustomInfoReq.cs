// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSSetSparkCustomInfoReq // TypeDefIndex: 9845
{

	// Fields
	[ProtoMember(1)]
	public uint temper; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] appearance_item_ids; // 0x18
	[ProtoMember(3)]
	public bool show_spark_in_lobby; // 0x20
	[ProtoMember(4)]
	public bool show_collab_spark; // 0x21
	[ProtoMember(5)]
	public uint appearance_stage; // 0x24
	[ProtoMember(6)]
	public List<SparkStageAppearance> stage_appearance_items; // 0x28
	[ProtoMember(7)]
	public bool is_first_choose_temper; // 0x30
	[ProtoMember(8)]
	public bool is_system_choose_temper; // 0x31
	[ProtoMember(9)]
	public uint color_id; // 0x34

	// Methods

	// RVA: 0x3DB43DC Offset: 0x3DB43DC VA: 0x3DB43DC
	public void .ctor() { }
}
