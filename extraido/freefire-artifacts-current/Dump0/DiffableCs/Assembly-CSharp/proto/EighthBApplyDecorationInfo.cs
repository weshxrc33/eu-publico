// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EighthBApplyDecorationInfo : IMessage // TypeDefIndex: 7359
{

	// Fields
	[ProtoMember(1)]
	public List<EighthBApplyDecoration> eighthb_apply_decorations; // 0x10
	[ProtoMember(2)]
	public bool is_apply_group_leader; // 0x18
	[DefaultValue("")]
	[ProtoMember(3)]
	public string ai_train; // 0x20

	// Methods

	// RVA: 0x3A91268 Offset: 0x3A91268 VA: 0x3A91268
	public void .ctor() { }

	// RVA: 0x3A91320 Offset: 0x3A91320 VA: 0x3A91320 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
