// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSOpenBundleReq // TypeDefIndex: 7792
{

	// Fields
	[ProtoMember(2)]
	public ulong room_id; // 0x10
	[ProtoMember(3, IsPacked = true)]
	public uint[] bundle_id_list; // 0x18

	// Methods

	// RVA: 0x3A9BA0C Offset: 0x3A9BA0C VA: 0x3A9BA0C
	public void .ctor() { }
}
