// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CallbackTaskDesc // TypeDefIndex: 10456
{

	// Fields
	[ProtoMember(1)]
	public uint callback_id; // 0x10
	[ProtoMember(2)]
	public uint task_id; // 0x14
	[DefaultValue("")]
	[ProtoMember(3)]
	public string act_text; // 0x18
	[ProtoMember(5)]
	public EFriend.CallbackTaskCdtType cdt_type; // 0x20
	[ProtoMember(6)]
	public uint cdt_value; // 0x24
	[ProtoMember(7)]
	public List<AwardDesc> awards; // 0x28
	[ProtoMember(8)]
	public uint gopos; // 0x30
	[ProtoMember(9)]
	[DefaultValue("")]
	public string sub_gopos; // 0x38
	[DefaultValue("")]
	[ProtoMember(10)]
	public string language; // 0x40

	// Methods

	// RVA: 0x3EC6424 Offset: 0x3EC6424 VA: 0x3EC6424
	public void .ctor() { }
}
