// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GachaLuckyData // TypeDefIndex: 25118
{

	// Fields
	public uint ChestID; // 0x10
	public uint LuckyId; // 0x14
	public UIModelGacha.GachaLuckyType Type; // 0x18
	public uint FirstSuperPrizeDrawCount; // 0x1C
	public float LuckyPercent; // 0x20
	public uint SuperPrizeMonthly; // 0x24
	public uint MultiplePrizeAtOnce; // 0x28
	public string Title; // 0x30
	public string Description; // 0x38
	public uint EmojiRainId; // 0x40
	public uint ParamA; // 0x44
	public uint ParamB; // 0x48
	public uint ParamC; // 0x4C

	// Methods

	// RVA: 0x45B183C Offset: 0x45B183C VA: 0x45B183C
	public void ProcessGainFirstSuperPrizeEarly(uint chestId, ChestLuckyRemindConfigDesc desc, uint drawCount, float luckyPercent) { }

	// RVA: 0x45B1924 Offset: 0x45B1924 VA: 0x45B1924
	public void ProcessGainFirstPrizeEarly(uint chestId, ChestLuckyRemindConfigDesc desc, uint drawCount, float luckyPercent) { }

	// RVA: 0x45B1A0C Offset: 0x45B1A0C VA: 0x45B1A0C
	public void ProcessAccumulatedSuperPrizesMonthly(uint chestId, ChestLuckyRemindConfigDesc desc, uint superPrizeMonthly) { }

	// RVA: 0x45B1AE0 Offset: 0x45B1AE0 VA: 0x45B1AE0
	public void ProcessMultiplePrizesAtOnce(uint chestId, ChestLuckyRemindConfigDesc desc, uint prizeCount) { }

	// RVA: 0x45B1BB4 Offset: 0x45B1BB4 VA: 0x45B1BB4
	public void .ctor() { }
}
