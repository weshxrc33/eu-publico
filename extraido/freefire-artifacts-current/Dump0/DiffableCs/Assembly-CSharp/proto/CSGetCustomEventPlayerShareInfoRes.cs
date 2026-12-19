// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetCustomEventPlayerShareInfoRes // TypeDefIndex: 9207
{

	// Fields
	[ProtoMember(1)]
	public List<AssistanceInfo> assistance_infos; // 0x10
	[ProtoMember(2, IsPacked = true)]
	public uint[] claimed_progress_id; // 0x18

	// Methods

	// RVA: 0x3CAF650 Offset: 0x3CAF650 VA: 0x3CAF650
	public void .ctor() { }
}
