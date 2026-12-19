// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WebViewSettingDesc : IMessage // TypeDefIndex: 10853
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string url; // 0x18
	[ProtoMember(3)]
	public bool use_web_page; // 0x20
	[ProtoMember(4)]
	public bool hardware_acceleration; // 0x21
	[DefaultValue("")]
	[ProtoMember(5)]
	public string mod_user_agent; // 0x28

	// Methods

	// RVA: 0x40A7AB4 Offset: 0x40A7AB4 VA: 0x40A7AB4
	public void .ctor() { }

	// RVA: 0x40A7B28 Offset: 0x40A7B28 VA: 0x40A7B28 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
