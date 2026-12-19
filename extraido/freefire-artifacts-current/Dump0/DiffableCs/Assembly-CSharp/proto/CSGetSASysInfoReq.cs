// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSASysInfoReq // TypeDefIndex: 10169
{

	// Fields
	[ProtoMember(1)]
	public bool is_replay; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public ulong[] highlight_match_ids; // 0x18

	// Methods

	// RVA: 0x3DBB938 Offset: 0x3DBB938 VA: 0x3DBB938
	public void .ctor() { }
}
