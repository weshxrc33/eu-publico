// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NewPlayerLimitedTaskMainDesc // TypeDefIndex: 10489
{

	// Fields
	[ProtoMember(1)]
	public long start_time; // 0x10
	[ProtoMember(2)]
	public long end_time; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] new_task_id; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string key; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string cdn; // 0x30
	[ProtoMember(6)]
	public uint go_pos; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string sub_go_pos; // 0x40

	// Methods

	// RVA: 0x3FB5618 Offset: 0x3FB5618 VA: 0x3FB5618
	public void .ctor() { }
}
