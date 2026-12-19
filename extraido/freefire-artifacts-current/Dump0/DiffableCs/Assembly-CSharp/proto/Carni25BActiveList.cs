// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class Carni25BActiveList // TypeDefIndex: 9887
{

	// Fields
	[ProtoMember(1)]
	public List<Carni25BActiveList.ActiveInfo> infos; // 0x10

	// Methods

	// RVA: 0x3DB5374 Offset: 0x3DB5374 VA: 0x3DB5374
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class TimeInfo // TypeDefIndex: 9885
{

	// Fields
	[ProtoMember(1)]
	public long update_time; // 0x10

	// Methods

	// RVA: 0x3DB5400 Offset: 0x3DB5400 VA: 0x3DB5400
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class ActiveInfo // TypeDefIndex: 9886
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public long update_time; // 0x18

	// Methods

	// RVA: 0x3DB5408 Offset: 0x3DB5408 VA: 0x3DB5408
	public void .ctor() { }
}
