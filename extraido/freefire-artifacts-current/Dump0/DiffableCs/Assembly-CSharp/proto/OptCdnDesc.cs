// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class OptCdnDesc // TypeDefIndex: 8202
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string region; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string language; // 0x20
	[ProtoMember(4)]
	public long start_time; // 0x28
	[ProtoMember(5)]
	public long end_time; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string image_url; // 0x38
	[ProtoMember(7)]
	[DefaultValue("")]
	public string link_url; // 0x40

	// Methods

	// RVA: 0x3BAA7A0 Offset: 0x3BAA7A0 VA: 0x3BAA7A0
	public void .ctor() { }
}
