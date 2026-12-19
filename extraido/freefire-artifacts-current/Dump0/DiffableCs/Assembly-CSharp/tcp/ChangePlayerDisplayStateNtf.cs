// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class ChangePlayerDisplayStateNtf // TypeDefIndex: 1890
{

	// Fields
	[ProtoMember(1)]
	public ulong changed_account_id; // 0x10
	[ProtoMember(2)]
	public EGroup.PlayerDisplayState display_state; // 0x18
	[ProtoMember(3)]
	public bool ready; // 0x1C

	// Methods

	// RVA: 0x2209744 Offset: 0x2209744 VA: 0x2209744
	public void .ctor() { }
}
