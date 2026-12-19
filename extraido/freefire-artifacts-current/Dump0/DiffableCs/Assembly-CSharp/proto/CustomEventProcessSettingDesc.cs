// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomEventProcessSettingDesc // TypeDefIndex: 10507
{

	// Fields
	[ProtoMember(1)]
	public uint custom_event_id; // 0x10
	[ProtoMember(2)]
	public uint process_id; // 0x14
	[ProtoMember(3)]
	public ulong start_value; // 0x18
	[ProtoMember(4)]
	public ulong end_value; // 0x20
	[ProtoMember(5)]
	public uint time_span; // 0x28
	[ProtoMember(6)]
	public List<AwardDesc> awards; // 0x30

	// Methods

	// RVA: 0x3FB6FDC Offset: 0x3FB6FDC VA: 0x3FB6FDC
	public void .ctor() { }
}
