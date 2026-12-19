// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class PrimeSettingDesc // TypeDefIndex: 10735
{

	// Fields
	[ProtoMember(1)]
	public long open_time; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string guide_cdn; // 0x18
	[ProtoMember(3)]
	public PrimeSettingCDNCollect cdn_collection; // 0x20

	// Methods

	// RVA: 0x3FBF538 Offset: 0x3FBF538 VA: 0x3FBF538
	public void .ctor() { }
}
