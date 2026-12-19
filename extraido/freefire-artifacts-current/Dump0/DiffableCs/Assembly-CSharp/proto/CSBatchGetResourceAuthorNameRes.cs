// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSBatchGetResourceAuthorNameRes // TypeDefIndex: 8949
{

	// Fields
	[ProtoMember(1)]
	public List<CSBatchGetResourceAuthorNameRes.Detail> details; // 0x10

	// Methods

	// RVA: 0x3CA5C04 Offset: 0x3CA5C04 VA: 0x3CA5C04
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class Detail // TypeDefIndex: 8948
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	[DefaultValue("")]
	public string nickname; // 0x18
	[ProtoMember(3)]
	public uint head_pic; // 0x20

	// Methods

	// RVA: 0x3CA5C90 Offset: 0x3CA5C90 VA: 0x3CA5C90
	public void .ctor() { }
}
