// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class CSGetSeventhBSettingRes // TypeDefIndex: 9441
{

	// Fields
	[ProtoMember(1)]
	public List<BigEventProgressAwardDesc> progress_awards; // 0x10
	[ProtoMember(2)]
	public BigEventProgressCycleAwardDesc cycle_award; // 0x18
	[ProtoMember(3)]
	public SeventhBSettingDesc settings; // 0x20
	[ProtoMember(4)]
	public List<SeventhBChapterDesc> chapters; // 0x28
	[ProtoMember(5)]
	public List<SeventhBPictureDesc> pictures; // 0x30
	[ProtoMember(6)]
	public List<SeventhBDataDesc> datas; // 0x38
	[ProtoMember(7)]
	public List<SeventhBEasterEggDesc> eastereggs; // 0x40
	[ProtoMember(8)]
	public List<SeventhBSpecialDataDesc> special_datas; // 0x48
	[ProtoMember(9)]
	public List<BigEventShowAwardDesc> show_rewards; // 0x50

	// Methods

	// RVA: 0x3DAC02C Offset: 0x3DAC02C VA: 0x3DAC02C
	public void .ctor() { }
}
