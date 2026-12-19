// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EighthBDistributeSettingDesc // TypeDefIndex: 10978
{

	// Fields
	[ProtoMember(1)]
	public uint distribute_item_id; // 0x10
	[ProtoMember(2)]
	public List<AwardDesc> award; // 0x18
	[ProtoMember(3)]
	public uint recruit_gopos; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string recruit_sub_gopos; // 0x28
	[ProtoMember(5)]
	public uint gopos; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string sub_gopos; // 0x38
	[ProtoMember(7)]
	public uint preheat_draw_times; // 0x40

	// Methods

	// RVA: 0x40ADA8C Offset: 0x40ADA8C VA: 0x40ADA8C
	public void .ctor() { }
}
