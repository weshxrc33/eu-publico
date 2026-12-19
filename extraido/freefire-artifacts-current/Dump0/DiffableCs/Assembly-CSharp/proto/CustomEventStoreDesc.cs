// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CustomEventStoreDesc // TypeDefIndex: 10776
{

	// Fields
	[ProtoMember(1)]
	public uint store_id; // 0x10
	[ProtoMember(2)]
	public uint event_id; // 0x14
	[ProtoMember(3)]
	public uint store_type; // 0x18
	[ProtoMember(4)]
	public long start_time; // 0x20
	[ProtoMember(5)]
	public long end_time; // 0x28
	[ProtoMember(6)]
	public long start_show_time; // 0x30
	[ProtoMember(7)]
	public long end_show_time; // 0x38

	// Methods

	// RVA: 0x3FC1C34 Offset: 0x3FC1C34 VA: 0x3FC1C34
	public void .ctor() { }
}
