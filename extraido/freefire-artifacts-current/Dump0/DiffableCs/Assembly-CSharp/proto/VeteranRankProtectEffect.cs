// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class VeteranRankProtectEffect // TypeDefIndex: 7592
{

	// Fields
	[ProtoMember(1)]
	public uint max_protect_times; // 0x10
	[ProtoMember(2)]
	public uint protected_times; // 0x14
	[ProtoMember(3)]
	public long update_time; // 0x18
	[ProtoMember(4)]
	public long now_unix; // 0x20
	[ProtoMember(5)]
	public bool effected; // 0x28

	// Methods

	// RVA: 0x3A95AE4 Offset: 0x3A95AE4 VA: 0x3A95AE4
	public void .ctor() { }
}
