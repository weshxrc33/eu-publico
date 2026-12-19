// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetJumpsuitInfoRes // TypeDefIndex: 9017
{

	// Fields
	[ProtoMember(1)]
	public float curr_amount; // 0x10
	[ProtoMember(2)]
	public float curr_storage; // 0x14
	[ProtoMember(3)]
	public long update_time; // 0x18
	[ProtoMember(4)]
	public uint next_reset_time; // 0x20
	[ProtoMember(5, IsPacked = true)]
	public uint[] rewarded_stages; // 0x28
	[ProtoMember(6)]
	public uint rewarded_box_num; // 0x30
	[ProtoMember(7)]
	public List<JumpsuitHelpInfo> helper_list; // 0x38
	[ProtoMember(8, IsPacked = true)]
	public ulong[] helped_list; // 0x40

	// Methods

	// RVA: 0x3CA9804 Offset: 0x3CA9804 VA: 0x3CA9804
	public void .ctor() { }
}
