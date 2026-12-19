// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class EighthBNtf // TypeDefIndex: 1944
{

	// Fields
	[ProtoMember(1)]
	public uint ntf_reason; // 0x10
	[ProtoMember(2)]
	public ulong account_id; // 0x18
	[ProtoMember(3)]
	public uint distribute_item_id; // 0x20

	// Methods

	// RVA: 0x220A1E8 Offset: 0x220A1E8 VA: 0x220A1E8
	public void .ctor() { }
}
