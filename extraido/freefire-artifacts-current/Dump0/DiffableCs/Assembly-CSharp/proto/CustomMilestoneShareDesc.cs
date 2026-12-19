// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomMilestoneShareDesc // TypeDefIndex: 10530
{

	// Fields
	[ProtoMember(1)]
	public uint share_id; // 0x10
	[ProtoMember(2)]
	public uint activity_id; // 0x14
	[ProtoMember(3)]
	public uint stage_cdn_id; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] custom_title_cdn_ids; // 0x20

	// Methods

	// RVA: 0x3FB7CB4 Offset: 0x3FB7CB4 VA: 0x3FB7CB4
	public void .ctor() { }
}
