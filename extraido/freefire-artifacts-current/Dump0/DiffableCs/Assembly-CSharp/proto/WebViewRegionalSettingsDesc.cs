// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WebViewRegionalSettingsDesc : IMessage // TypeDefIndex: 11105
{

	// Fields
	[DefaultValue("")]
	[ProtoMember(1)]
	public string region; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string fallback_url; // 0x18

	// Methods

	// RVA: 0x41B0F40 Offset: 0x41B0F40 VA: 0x41B0F40
	public void .ctor() { }

	// RVA: 0x41B0FB4 Offset: 0x41B0FB4 VA: 0x41B0FB4 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
