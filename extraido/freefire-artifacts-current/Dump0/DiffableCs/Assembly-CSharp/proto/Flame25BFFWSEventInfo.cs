// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Flame25BFFWSEventInfo // TypeDefIndex: 9797
{

	// Fields
	[ProtoMember(1)]
	public List<Flame25BFFWSEventInfo.EventInfo> events; // 0x10

	// Methods

	// RVA: 0x3DB3520 Offset: 0x3DB3520 VA: 0x3DB3520
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class EventInfo // TypeDefIndex: 9796
{

	// Fields
	[ProtoMember(1)]
	public ulong event_serial_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string ffws_msg; // 0x18
	[ProtoMember(3)]
	[DefaultValue("")]
	public string ffws_extra; // 0x20
	[ProtoMember(4)]
	public uint period; // 0x28
	[ProtoMember(5)]
	public long begin_time; // 0x30
	[ProtoMember(6)]
	public long end_time; // 0x38

	// Methods

	// RVA: 0x3DB35AC Offset: 0x3DB35AC VA: 0x3DB35AC
	public void .ctor() { }
}
