// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class DailyProcess : IMessage // TypeDefIndex: 8254
{

	// Fields
	[ProtoMember(1)]
	public uint challenge_num; // 0x10
	[ProtoMember(2)]
	public List<DailyProcessStatus> daily_process_status; // 0x18

	// Methods

	// RVA: 0x3BAED70 Offset: 0x3BAED70 VA: 0x3BAED70
	public void .ctor() { }

	// RVA: 0x3BAEDFC Offset: 0x3BAEDFC VA: 0x3BAEDFC Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
