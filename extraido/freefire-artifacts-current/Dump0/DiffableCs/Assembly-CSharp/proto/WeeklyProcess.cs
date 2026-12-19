// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class WeeklyProcess : IMessage // TypeDefIndex: 8253
{

	// Fields
	[ProtoMember(1)]
	public uint week_id; // 0x10
	[ProtoMember(2)]
	public uint challenge_num; // 0x14
	[ProtoMember(3)]
	public List<WeeklyProcessStatus> weekly_process_status; // 0x18

	// Methods

	// RVA: 0x3BAEABC Offset: 0x3BAEABC VA: 0x3BAEABC
	public void .ctor() { }

	// RVA: 0x3BAEB48 Offset: 0x3BAEB48 VA: 0x3BAEB48 Slot: 4
	public void ParseFrom(ProtoReader reader) { }
}
