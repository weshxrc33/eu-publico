// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class NColor25BGameplayDesc // TypeDefIndex: 10960
{

	// Fields
	[ProtoMember(1)]
	public uint tab_id; // 0x10
	[DefaultValue("")]
	[ProtoMember(2)]
	public string tab_key; // 0x18
	[ProtoMember(3, IsPacked = true)]
	public uint[] cdn_id; // 0x20
	[ProtoMember(4)]
	[DefaultValue("")]
	public string tutorial; // 0x28
	[DefaultValue("")]
	[ProtoMember(5)]
	public string desc; // 0x30
	[DefaultValue("")]
	[ProtoMember(6)]
	public string title; // 0x38

	// Methods

	// RVA: 0x40AD40C Offset: 0x40AD40C VA: 0x40AD40C
	public void .ctor() { }
}
