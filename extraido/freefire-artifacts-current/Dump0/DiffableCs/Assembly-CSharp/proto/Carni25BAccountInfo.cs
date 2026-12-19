// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Carni25BAccountInfo // TypeDefIndex: 9888
{

	// Fields
	[ProtoMember(1)]
	public uint daily_msg_count; // 0x10
	[ProtoMember(2)]
	public long update_msg_time; // 0x18
	[ProtoMember(3)]
	public uint choose_progress_id; // 0x20
	[ProtoMember(4)]
	public uint fan_level; // 0x24
	[ProtoMember(5)]
	public List<Carni25BEvent> events; // 0x28
	[ProtoMember(6)]
	public List<Carni25BEvent> consume_events; // 0x30

	// Methods

	// RVA: 0x3DB5410 Offset: 0x3DB5410 VA: 0x3DB5410
	public void .ctor() { }
}
