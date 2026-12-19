// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WorkshopDirtyWord // TypeDefIndex: 2474
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string str_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string block_id; // 0x18
	[ProtoMember(3)]
	public uint word_filter_type; // 0x20
	[ProtoMember(4)]
	public List<string> dirty_words; // 0x28
	[ProtoMember(5)]
	public List<string> ban_reasons; // 0x30
	[ProtoMember(6, IsPacked = true)]
	public uint[] toxic_idx; // 0x38
	[ProtoMember(7)]
	public List<string> toxic_reasons; // 0x40

	// Methods

	// RVA: 0x2317A20 Offset: 0x2317A20 VA: 0x2317A20
	public void .ctor() { }
}
