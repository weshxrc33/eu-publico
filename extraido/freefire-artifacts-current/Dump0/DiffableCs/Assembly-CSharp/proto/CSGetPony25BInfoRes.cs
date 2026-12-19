// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetPony25BInfoRes // TypeDefIndex: 9642
{

	// Fields
	[ProtoMember(1)]
	public uint cur_progress; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress; // 0x18
	[ProtoMember(3)]
	public Pony25BDataList list_data; // 0x20

	// Methods

	// RVA: 0x3DB0354 Offset: 0x3DB0354 VA: 0x3DB0354
	public void .ctor() { }
}
