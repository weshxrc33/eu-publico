// Dll : Assembly-CSharp.dll
// Namespace: tcp
[ProtoContract]
public class WeaponPowerUpdateNtf // TypeDefIndex: 2463
{

	// Fields
	[ProtoMember(1)]
	public ulong account_id; // 0x10
	[ProtoMember(2)]
	public uint match_mode; // 0x18
	[ProtoMember(3)]
	public List<WeaponPowerUpdateInfo> info_list; // 0x20

	// Methods

	// RVA: 0x23175E8 Offset: 0x23175E8 VA: 0x23175E8
	public void .ctor() { }
}
