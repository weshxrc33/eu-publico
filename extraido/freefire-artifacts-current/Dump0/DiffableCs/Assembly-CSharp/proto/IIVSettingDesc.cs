// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class IIVSettingDesc // TypeDefIndex: 11012
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint token_consume; // 0x14
	[ProtoMember(3)]
	public uint token_multiply_times; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string tutorial_BR; // 0x20
	[ProtoMember(5)]
	[DefaultValue("")]
	public string tutorial_CS; // 0x28
	[ProtoMember(6)]
	public uint pink_task_id; // 0x30
	[ProtoMember(7)]
	public uint black_task_id; // 0x34
	[ProtoMember(8)]
	public uint rose_task_id; // 0x38
	[ProtoMember(9)]
	public AwardDesc award; // 0x40
	[ProtoMember(10)]
	public long cs_start_time; // 0x48
	[ProtoMember(11)]
	public long cs_end_time; // 0x50

	// Methods

	// RVA: 0x40AFCB0 Offset: 0x40AFCB0 VA: 0x40AFCB0
	public void .ctor() { }
}
