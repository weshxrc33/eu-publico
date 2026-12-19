// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBatchGetAccountCarni25BInfoRes // TypeDefIndex: 9898
{

	// Fields
	[ProtoMember(1)]
	public List<CSBatchGetAccountCarni25BInfoRes.AccountCarni25BInfo> account_infos; // 0x10

	// Methods

	// RVA: 0x3DB5680 Offset: 0x3DB5680 VA: 0x3DB5680
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class AccountCarni25BInfo // TypeDefIndex: 9897
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint fan_level; // 0x18
	[ProtoMember(3)]
	public List<Carni25BEvent> events; // 0x20
	[ProtoMember(4)]
	public List<Carni25BEvent> consume_events; // 0x28

	// Methods

	// RVA: 0x3DB570C Offset: 0x3DB570C VA: 0x3DB570C
	public void .ctor() { }
}
