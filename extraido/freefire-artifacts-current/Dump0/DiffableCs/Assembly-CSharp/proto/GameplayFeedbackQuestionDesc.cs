// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameplayFeedbackQuestionDesc // TypeDefIndex: 10866
{

	// Fields
	[ProtoMember(1)]
	public uint question_id; // 0x10
	[ProtoMember(2)]
	public uint pre_option_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string key; // 0x18
	[ProtoMember(4, IsPacked = true)]
	public uint[] option_id; // 0x20
	[ProtoMember(5)]
	public bool is_single; // 0x28
	[ProtoMember(6)]
	[DefaultValue("")]
	public string key2; // 0x30

	// Methods

	// RVA: 0x40A89F0 Offset: 0x40A89F0 VA: 0x40A89F0
	public void .ctor() { }
}
