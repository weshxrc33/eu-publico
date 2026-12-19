// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ClientVeteranTaskDesc // TypeDefIndex: 8535
{

	// Fields
	[ProtoMember(1)]
	public uint task_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string act_text; // 0x18
	[ProtoMember(3)]
	public uint task_class; // 0x20
	[ProtoMember(4)]
	public uint cdt_value; // 0x24
	[ProtoMember(5)]
	public List<AwardDesc> awards; // 0x28
	[ProtoMember(6)]
	public uint pre_cdt_value3; // 0x30
	[ProtoMember(7)]
	public EActivity.CircleType circle_type; // 0x34
	[ProtoMember(8)]
	public uint activeness; // 0x38
	[ProtoMember(9)]
	public EAttendance.VeteranTaskType task_type; // 0x3C
	[ProtoMember(10)]
	public uint go_pos; // 0x40
	[ProtoMember(11)]
	[DefaultValue("")]
	public string sub_gops; // 0x48

	// Methods

	// RVA: 0x3C9AC14 Offset: 0x3C9AC14 VA: 0x3C9AC14
	public void .ctor() { }
}
