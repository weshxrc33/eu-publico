// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class SixthBNtf // TypeDefIndex: 1933
{

	// Fields
	[ProtoMember(1)]
	public uint ntf_reason; // 0x10
	[ProtoMember(2)]
	public ulong account_id; // 0x18
	[ProtoMember(3)]
	public uint match_distributions; // 0x20

	// Methods

	// RVA: 0x220A10C Offset: 0x220A10C VA: 0x220A10C
	public void .ctor() { }
}
