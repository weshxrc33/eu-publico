// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class Create25BBNtf // TypeDefIndex: 1943
{

	// Fields
	[ProtoMember(1)]
	public bool has_build_claimable; // 0x10
	[ProtoMember(2)]
	public uint total_build_count; // 0x14
	[ProtoMember(3)]
	public List<Create25BBuildInfo> build_infos; // 0x18

	// Methods

	// RVA: 0x220A15C Offset: 0x220A15C VA: 0x220A15C
	public void .ctor() { }
}
