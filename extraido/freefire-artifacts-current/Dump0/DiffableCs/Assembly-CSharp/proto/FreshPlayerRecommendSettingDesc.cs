// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class FreshPlayerRecommendSettingDesc // TypeDefIndex: 10462
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public bool open_switch; // 0x18
	[ProtoMember(3)]
	public long register_time_limit; // 0x20
	[ProtoMember(4)]
	public uint level_limit; // 0x28
	[ProtoMember(5)]
	public uint batch_count; // 0x2C
	[ProtoMember(6)]
	public uint public_pool_count; // 0x30

	// Methods

	// RVA: 0x3EC6AB0 Offset: 0x3EC6AB0 VA: 0x3EC6AB0
	public void .ctor() { }
}
