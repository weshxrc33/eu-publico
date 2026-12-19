// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetFFWS2022BSettingRes // TypeDefIndex: 9216
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> unlock_box; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc unlimit_box; // 0x18
	[ProtoMember(3)]
	public List<FFWS2022BEsportsCardCollectionDesc> card; // 0x20
	[ProtoMember(4)]
	public List<AwardDesc> card_award; // 0x28
	[ProtoMember(5)]
	public FFWSMiscSettingDesc setting; // 0x30

	// Methods

	// RVA: 0x3CAFB64 Offset: 0x3CAFB64 VA: 0x3CAFB64
	public void .ctor() { }
}
