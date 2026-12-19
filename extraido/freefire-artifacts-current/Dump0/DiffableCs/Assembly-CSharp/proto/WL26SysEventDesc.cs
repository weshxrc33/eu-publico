// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WL26SysEventDesc // TypeDefIndex: 11154
{

	// Fields
	[ProtoMember(1)]
	public ELimitedEvent.WL26SysEventType event_id; // 0x10
	[ProtoMember(2)]
	public uint trigger_result; // 0x14
	[ProtoMember(3)]
	public uint weight; // 0x18
	[ProtoMember(4)]
	public uint free_roll_num; // 0x1C

	// Methods

	// RVA: 0x41B3890 Offset: 0x41B3890 VA: 0x41B3890
	public void .ctor() { }
}
