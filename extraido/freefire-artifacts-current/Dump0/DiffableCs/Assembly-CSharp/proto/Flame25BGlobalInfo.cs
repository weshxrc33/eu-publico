// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Flame25BGlobalInfo // TypeDefIndex: 9795
{

	// Fields
	[ProtoMember(1)]
	public List<Flame25BGlobalInfo.Flame25BGlobalEvent> globals; // 0x10

	// Methods

	// RVA: 0x3DB348C Offset: 0x3DB348C VA: 0x3DB348C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class Flame25BGlobalEvent // TypeDefIndex: 9794
{

	// Fields
	[ProtoMember(1)]
	public ulong event_serial_id; // 0x10
	[ProtoMember(2)]
	public uint event_id; // 0x18
	[ProtoMember(3)]
	public uint event_type; // 0x1C
	[ProtoMember(4)]
	public long event_time; // 0x20
	[ProtoMember(5)]
	public uint event_value; // 0x28
	[ProtoMember(6)]
	public ulong account_id; // 0x30
	[ProtoMember(7)]
	public uint like_count; // 0x38

	// Methods

	// RVA: 0x3DB3518 Offset: 0x3DB3518 VA: 0x3DB3518
	public void .ctor() { }
}
