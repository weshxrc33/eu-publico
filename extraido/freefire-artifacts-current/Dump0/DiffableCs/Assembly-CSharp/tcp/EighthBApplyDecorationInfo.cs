// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EighthBApplyDecorationInfo : IMessage // TypeDefIndex: 2414
{

	// Fields
	[ProtoMember(1)]
	public List<EighthBApplyDecoration> eighthb_apply_decorations; // 0x10
	[ProtoMember(2)]
	public bool is_apply_group_leader; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string ai_train; // 0x20

	// Methods

	// RVA: 0x2315E74 Offset: 0x2315E74 VA: 0x2315E74
	public void .ctor() { }

	// RVA: 0x2315F2C Offset: 0x2315F2C VA: 0x2315F2C Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
