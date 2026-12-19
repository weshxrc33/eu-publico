// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SocialProfileInfo // TypeDefIndex: 7264
{

	// Fields
	[ProtoMember(1)]
	[DefaultValue("")]
	public string name; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string platform_uid; // 0x18
	[ProtoMember(3)]
	public uint platform; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string icon; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string web_url; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string ios_url; // 0x38
	[DefaultValue("")]
	[ProtoMember(7)]
	public string android_url; // 0x40

	// Methods

	// RVA: 0x3A8F04C Offset: 0x3A8F04C VA: 0x3A8F04C
	public void .ctor() { }
}
