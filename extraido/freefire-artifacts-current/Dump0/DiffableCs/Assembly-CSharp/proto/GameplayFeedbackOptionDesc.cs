// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class GameplayFeedbackOptionDesc // TypeDefIndex: 10868
{

	// Fields
	[ProtoMember(1)]
	public uint option_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string key; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] exclusive; // 0x20
	[ProtoMember(4)]
	public bool text_box; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string key2; // 0x30

	// Methods

	// RVA: 0x40A8AC8 Offset: 0x40A8AC8 VA: 0x40A8AC8
	public void .ctor() { }
}
