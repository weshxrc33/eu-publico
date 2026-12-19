// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class BPAccountExpChangeNtf // TypeDefIndex: 1726
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint exp_before; // 0x18
	[ProtoMember(3)]
	public uint exp_after; // 0x1C

	// Methods

	// RVA: 0x2202054 Offset: 0x2202054 VA: 0x2202054
	public void .ctor() { }
}
