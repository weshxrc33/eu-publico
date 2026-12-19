// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class ReceivedRedEnvelope // TypeDefIndex: 6775
{

	// Fields
	[ProtoMember(1)]
	public uint boss_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string boss_name; // 0x18
	[ProtoMember(3)]
	public uint coins; // 0x20
	[ProtoMember(4)]
	public uint gems; // 0x24
	[ProtoMember(5)]
	public List<Item> items; // 0x28
	[ProtoMember(6)]
	public bool is_lucky; // 0x30

	// Methods

	// RVA: 0x3A872D4 Offset: 0x3A872D4 VA: 0x3A872D4
	public void .ctor() { }
}
