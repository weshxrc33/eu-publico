// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetBigEventTokenInfoRes // TypeDefIndex: 8731
{

	// Fields
	[ProtoMember(1)]
	public List<CSGetBigEventTokenInfoRes.TokenInfo> tokens; // 0x10

	// Methods

	// RVA: 0x3CA0800 Offset: 0x3CA0800 VA: 0x3CA0800
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class TokenInfo // TypeDefIndex: 8730
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public int token_total; // 0x14
	[ProtoMember(3)]
	public int compensation_count; // 0x18

	// Methods

	// RVA: 0x3CA088C Offset: 0x3CA088C VA: 0x3CA088C
	public void .ctor() { }
}
