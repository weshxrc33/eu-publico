// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetVisitorsRes // TypeDefIndex: 7537
{

	// Fields
	[ProtoMember(1)]
	public List<CSGetVisitorsRes.VisitorRecord> visitors; // 0x10
	[ProtoMember(2)]
	public uint total_num; // 0x18
	[ProtoMember(3)]
	public uint today_num; // 0x1C

	// Methods

	// RVA: 0x3A94320 Offset: 0x3A94320 VA: 0x3A94320
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class VisitorRecord // TypeDefIndex: 7536
{

	// Fields
	[ProtoMember(1)]
	public AccountInfoBasic info; // 0x10
	[ProtoMember(2)]
	public long visit_at; // 0x18
	[ProtoMember(3)]
	public bool liked; // 0x20

	// Methods

	// RVA: 0x3A943AC Offset: 0x3A943AC VA: 0x3A943AC
	public void .ctor() { }
}
