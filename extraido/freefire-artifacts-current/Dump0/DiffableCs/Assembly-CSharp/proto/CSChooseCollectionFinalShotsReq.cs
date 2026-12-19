// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseCollectionFinalShotsReq // TypeDefIndex: 7761
{

	// Fields
	[ProtoMember(1)]
	public ulong group_id; // 0x10
	[ProtoMember(2)]
	public ulong room_id; // 0x18
	[ProtoMember(3)]
	public List<WeaponFinalShotItem> final_shots; // 0x20

	// Methods

	// RVA: 0x3A9AE10 Offset: 0x3A9AE10 VA: 0x3A9AE10
	public void .ctor() { }
}
