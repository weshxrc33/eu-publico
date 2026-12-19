// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSClaimBigEventTokenCompensationRes // TypeDefIndex: 8734
{

	// Fields
	[ProtoMember(1)]
	public List<CSClaimBigEventTokenCompensationRes.TokenInfo> tokens; // 0x10

	// Methods

	// RVA: 0x3CA089C Offset: 0x3CA089C VA: 0x3CA089C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public class TokenInfo // TypeDefIndex: 8733
{

	// Fields
	[ProtoMember(1)]
	public uint token_id; // 0x10
	[ProtoMember(2)]
	public uint count; // 0x14

	// Methods

	// RVA: 0x3CA0928 Offset: 0x3CA0928 VA: 0x3CA0928
	public void .ctor() { }
}
