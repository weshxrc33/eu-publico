// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WorkshopCreatorFeedbackConfig // TypeDefIndex: 8889
{

	// Fields
	[ProtoMember(1)]
	public uint desc_max_len; // 0x10
	[ProtoMember(2)]
	public uint screenshot_max_num; // 0x14
	[ProtoMember(3)]
	public ulong screenshot_max_size; // 0x18
	[ProtoMember(4)]
	public List<string> screenshot_format; // 0x20
	[ProtoMember(5)]
	public uint video_max_num; // 0x28
	[ProtoMember(6)]
	public ulong video_max_size; // 0x30
	[ProtoMember(7)]
	public List<string> video_format; // 0x38
	[ProtoMember(8)]
	public uint submit_interval_sec; // 0x40

	// Methods

	// RVA: 0x3CA3E44 Offset: 0x3CA3E44 VA: 0x3CA3E44
	public void .ctor() { }
}
