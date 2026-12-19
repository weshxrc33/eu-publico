// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class RampagePointsUpdateNtf // TypeDefIndex: 1927
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public ulong rampage_points; // 0x18
	[ProtoMember(3)]
	public uint rampage_rank; // 0x20

	// Methods

	// RVA: 0x220A024 Offset: 0x220A024 VA: 0x220A024
	public void .ctor() { }
}
