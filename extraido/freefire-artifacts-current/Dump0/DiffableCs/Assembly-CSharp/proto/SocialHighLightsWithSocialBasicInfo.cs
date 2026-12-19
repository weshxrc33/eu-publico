// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class SocialHighLightsWithSocialBasicInfo : IMessage // TypeDefIndex: 6623
{

	// Fields
	[ProtoMember(1)]
	public List<SocialHighLight> social_high_lights; // 0x10
	[ProtoMember(2)]
	public SocialBasicInfo social_basic_info; // 0x18

	// Methods

	// RVA: 0x398A5B8 Offset: 0x398A5B8 VA: 0x398A5B8
	public void .ctor() { }

	// RVA: 0x398A644 Offset: 0x398A644 VA: 0x398A644 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
