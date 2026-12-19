// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSixthBWarmUpInfoRes // TypeDefIndex: 8662
{

	// Fields
	[ProtoMember(1)]
	public uint consumed_token_cnt; // 0x10
	[ProtoMember(2)]
	public uint claimed_times; // 0x14
	[ProtoMember(3)]
	public List<SixthBBulletComment> friend_comments; // 0x18
	[ProtoMember(4)]
	public List<SixthBBulletComment> mock_comments; // 0x20
	[ProtoMember(5)]
	public uint world_progress_numerator; // 0x28
	[ProtoMember(6)]
	public uint world_progress_denominator; // 0x2C

	// Methods

	// RVA: 0x3C9F4BC Offset: 0x3C9F4BC VA: 0x3C9F4BC
	public void .ctor() { }
}
