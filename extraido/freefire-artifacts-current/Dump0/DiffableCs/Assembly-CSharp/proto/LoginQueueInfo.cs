// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class LoginQueueInfo : IMessage // TypeDefIndex: 7006
{

	// Fields
	[ProtoMember(1)]
	public bool Allow; // 0x10
	[ProtoMember(2)]
	public uint queue_position; // 0x14
	[ProtoMember(3)]
	public uint need_wait_secs; // 0x18
	[ProtoMember(4)]
	public bool queue_is_full; // 0x1C

	// Methods

	// RVA: 0x3A8ADE4 Offset: 0x3A8ADE4 VA: 0x3A8ADE4
	public void .ctor() { }

	// RVA: 0x3A8ADEC Offset: 0x3A8ADEC VA: 0x3A8ADEC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
