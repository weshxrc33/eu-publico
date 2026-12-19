// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WeaponExpUpdateNtf // TypeDefIndex: 1569
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public List<WeaponExpUpdateInfo> info_list; // 0x18
	[ProtoMember(3)]
	public bool has_unclaimed; // 0x20

	// Methods

	// RVA: 0x22005F8 Offset: 0x22005F8 VA: 0x22005F8
	public void .ctor() { }
}
