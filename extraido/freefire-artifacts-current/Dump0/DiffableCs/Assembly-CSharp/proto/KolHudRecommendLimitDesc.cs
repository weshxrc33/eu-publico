// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class KolHudRecommendLimitDesc // TypeDefIndex: 11052
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string region; // 0x10
	[ProtoMember(2)]
	public uint upload_count_limit; // 0x18
	[ProtoMember(3)]
	public uint tag_limit; // 0x1C
	[ProtoMember(4)]
	public uint title_limit; // 0x20
	[ProtoMember(5)]
	public uint desc_limit; // 0x24
	[ProtoMember(6)]
	public uint hot_std; // 0x28
	[ProtoMember(7)]
	public uint rank_std; // 0x2C

	// Methods

	// RVA: 0x40B1688 Offset: 0x40B1688 VA: 0x40B1688
	public void .ctor() { }
}
