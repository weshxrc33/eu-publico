// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AIAssistantSuggestedQuestionsTableDesc : IMessage // TypeDefIndex: 10800
{

	// Fields
	[ProtoMember(1)]
	public uint id; // 0x10
	[ProtoMember(2)]
	public uint scene_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string input; // 0x18
	[DefaultValue("")]
	[ProtoMember(4)]
	public string note; // 0x20

	// Methods

	// RVA: 0x3FC39B4 Offset: 0x3FC39B4 VA: 0x3FC39B4
	public void .ctor() { }

	// RVA: 0x3FC3A28 Offset: 0x3FC3A28 VA: 0x3FC3A28 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
