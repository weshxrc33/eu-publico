// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopDirtyWord // TypeDefIndex: 7086
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string str_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string block_id; // 0x18
	[ProtoMember(3)]
	public EWorkshop.WordFilterType word_filter_type; // 0x20
	[ProtoMember(4)]
	public List<string> dirty_words; // 0x28
	[ProtoMember(5)]
	public List<string> ban_reasons; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string model_result; // 0x38
	[ProtoMember(7)]
	public List<WorkshopDirtyWordDetail> dirty_word_list; // 0x40
	[ProtoMember(8, IsPacked = true)]
	public uint[] toxic_idx; // 0x48
	[ProtoMember(9)]
	public List<string> toxic_reasons; // 0x50

	// Methods

	// RVA: 0x3A8BB30 Offset: 0x3A8BB30 VA: 0x3A8BB30
	public void .ctor() { }
}
