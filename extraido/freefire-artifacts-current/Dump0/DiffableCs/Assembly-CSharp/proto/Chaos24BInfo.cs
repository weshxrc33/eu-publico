// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Chaos24BInfo // TypeDefIndex: 7273
{

	// Fields
	[ProtoMember(1)]
	public List<Chaos24BInfo.PlayEventInfo> infos; // 0x10

	// Methods

	// RVA: 0x3A8F1F0 Offset: 0x3A8F1F0 VA: 0x3A8F1F0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class PlayEventInfo // TypeDefIndex: 7272
{

	// Fields
	[ProtoMember(1)]
	public uint period; // 0x10
	[ProtoMember(2)]
	public uint play_event_id; // 0x14
	[ProtoMember(3)]
	public uint consume_num; // 0x18

	// Methods

	// RVA: 0x3A8F27C Offset: 0x3A8F27C VA: 0x3A8F27C
	public void .ctor() { }
}
