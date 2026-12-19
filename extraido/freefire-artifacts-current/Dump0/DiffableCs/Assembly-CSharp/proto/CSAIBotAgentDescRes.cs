// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSAIBotAgentDescRes // TypeDefIndex: 9687
{

	// Fields
	[ProtoMember(1)]
	public List<BotAgentPromptDesc> prompt_list; // 0x10
	[ProtoMember(2)]
	public List<BotAgentECADesc> eca_list; // 0x18
	[ProtoMember(3)]
	public List<CSBotAgentPromptDesc> cs_prompt_list; // 0x20
	[ProtoMember(4)]
	public List<CSBotAgentECADesc> cs_eca_list; // 0x28

	// Methods

	// RVA: 0x3DB0D40 Offset: 0x3DB0D40 VA: 0x3DB0D40
	public void .ctor() { }
}
