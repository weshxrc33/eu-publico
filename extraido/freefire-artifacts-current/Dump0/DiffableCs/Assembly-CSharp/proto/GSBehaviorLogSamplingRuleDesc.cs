// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GSBehaviorLogSamplingRuleDesc // TypeDefIndex: 11161
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public bool enabled; // 0x18
	[ProtoMember(3)]
	public long effective_date; // 0x20
	[ProtoMember(4)]
	public uint start_group; // 0x28
	[ProtoMember(5)]
	public uint daily_group_count; // 0x2C
	[ProtoMember(6)]
	public double sampling_probability; // 0x30

	// Methods

	// RVA: 0x41B4190 Offset: 0x41B4190 VA: 0x41B4190
	public void .ctor() { }
}
