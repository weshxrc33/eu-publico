// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class BotAgentPromptDesc // TypeDefIndex: 10980
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string lang; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string prompt; // 0x20
	[DefaultValue("")]
	[ProtoMember(4)]
	public string key; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string cdn; // 0x30
	[ProtoMember(6)]
	[DefaultValue("")]
	public string resource; // 0x38
	[ProtoMember(7)]
	public uint audio_type; // 0x40

	// Methods

	// RVA: 0x40ADC5C Offset: 0x40ADC5C VA: 0x40ADC5C
	public void .ctor() { }
}
