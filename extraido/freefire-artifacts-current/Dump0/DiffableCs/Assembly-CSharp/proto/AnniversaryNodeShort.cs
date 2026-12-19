// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class AnniversaryNodeShort // TypeDefIndex: 8558
{

	// Fields
	[ProtoMember(1)]
	public uint node_id; // 0x10
	[ProtoMember(2)]
	public ELimitedEvent.NodeStatus status; // 0x14
	[ProtoMember(3)]
	public uint unlocked_timestamp; // 0x18
	[ProtoMember(4)]
	public ulong materials_progress; // 0x20
	[ProtoMember(5)]
	public ulong materials_target; // 0x28

	// Methods

	// RVA: 0x3C9C328 Offset: 0x3C9C328 VA: 0x3C9C328
	public void .ctor() { }
}
