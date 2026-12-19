// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetAccountFFWS2022BInfoRes // TypeDefIndex: 9217
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_box_progress; // 0x18
	[ProtoMember(3)]
	public bool claim_card_collection_award; // 0x20

	// Methods

	// RVA: 0x3CAFC98 Offset: 0x3CAFC98 VA: 0x3CAFC98
	public void .ctor() { }
}
