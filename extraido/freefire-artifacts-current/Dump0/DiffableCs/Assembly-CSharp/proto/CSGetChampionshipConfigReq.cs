// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetChampionshipConfigReq // TypeDefIndex: 8469
{

	// Fields
	[ProtoMember(1)]
	public uint championship_type; // 0x10
	[ProtoMember(2)]
	public uint championship_id; // 0x14
	[ProtoMember(3)]
	[DefaultValue("")]
	public string language; // 0x18

	// Methods

	// RVA: 0x3C998C8 Offset: 0x3C998C8 VA: 0x3C998C8
	public void .ctor() { }
}
