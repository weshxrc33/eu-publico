// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class HippoInventoryUpdateNtf // TypeDefIndex: 1902
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public byte[] change_list; // 0x18

	// Methods

	// RVA: 0x2209A24 Offset: 0x2209A24 VA: 0x2209A24
	public void .ctor() { }
}
