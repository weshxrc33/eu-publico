// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSChooseLoadoutReq // TypeDefIndex: 7752
{

	// Fields
	[ProtoMember(1, IsPacked = true)]
	public uint[] loadouts; // 0x10
	[ProtoMember(2)]
	public ulong group_id; // 0x18
	[ProtoMember(3)]
	public ulong room_id; // 0x20

	// Methods

	// RVA: 0x3A9ACC0 Offset: 0x3A9ACC0 VA: 0x3A9ACC0
	public void .ctor() { }
}
