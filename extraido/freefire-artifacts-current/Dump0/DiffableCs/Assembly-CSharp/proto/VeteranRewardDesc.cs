// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VeteranRewardDesc // TypeDefIndex: 10302
{

	// Fields
	[ProtoMember(2)]
	public uint id; // 0x10
	[ProtoMember(3)]
	public AwardDesc award; // 0x18
	[ProtoMember(4)]
	[DefaultValue("")]
	public string cdn_url_key; // 0x20
	[ProtoMember(6)]
	public bool is_special; // 0x28
	[ProtoMember(8)]
	public VeteranAwardOutput award_output; // 0x30

	// Methods

	// RVA: 0x3DC1664 Offset: 0x3DC1664 VA: 0x3DC1664
	public void .ctor() { }
}
