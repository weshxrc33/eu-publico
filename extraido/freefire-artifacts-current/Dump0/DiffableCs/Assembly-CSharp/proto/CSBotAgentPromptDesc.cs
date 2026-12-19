// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBotAgentPromptDesc // TypeDefIndex: 10982
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string lang; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string prompt; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string key; // 0x28
	[ProtoMember(5)]
	[DefaultValue("")]
	public string cdn; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string resource; // 0x38
	[ProtoMember(7)]
	public uint audio_type; // 0x40

	// Methods

	// RVA: 0x40ADE08 Offset: 0x40ADE08 VA: 0x40ADE08
	public void .ctor() { }
}
