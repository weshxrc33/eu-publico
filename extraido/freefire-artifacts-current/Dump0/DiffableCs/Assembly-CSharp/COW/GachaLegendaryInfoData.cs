// Dll : Assembly-CSharp.dll
// Namespace: COW
public class GachaLegendaryInfoData : GachaPackageInfoData // TypeDefIndex: 25130
{

	// Fields
	[CompilerGenerated]
	private uint <TokenNum>k__BackingField; // 0x84
	[CompilerGenerated]
	private uint <TokenItemID>k__BackingField; // 0x88
	[CompilerGenerated]
	private uint <TokenID>k__BackingField; // 0x8C
	[CompilerGenerated]
	private bool <HasSpecialToken>k__BackingField; // 0x90
	[CompilerGenerated]
	private bool <FinishAllTokens>k__BackingField; // 0x91
	[CompilerGenerated]
	private uint <GuaranteedDrop>k__BackingField; // 0x94
	private const string COMPLETION_GIFTED_KEY = "TTCompletionGifted_{0}_{1}_{2}";
	private HashSet<uint> m_GiftedCdtValues; // 0x98
	private string m_GiftedCdtValuesKey; // 0xA0

	// Properties
	public uint TokenNum { get; set; }
	public uint TokenItemID { get; set; }
	public uint TokenID { get; set; }
	public bool HasSpecialToken { get; set; }
	public bool FinishAllTokens { get; set; }
	public uint GuaranteedDrop { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x45BB6AC Offset: 0x45BB6AC VA: 0x45BB6AC
	public uint get_TokenNum() { }

	[CompilerGenerated]
	// RVA: 0x45BB6B4 Offset: 0x45BB6B4 VA: 0x45BB6B4
	private void set_TokenNum(uint value) { }

	[CompilerGenerated]
	// RVA: 0x45BB6BC Offset: 0x45BB6BC VA: 0x45BB6BC
	public uint get_TokenItemID() { }

	[CompilerGenerated]
	// RVA: 0x45BB6C4 Offset: 0x45BB6C4 VA: 0x45BB6C4
	private void set_TokenItemID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x45BB6CC Offset: 0x45BB6CC VA: 0x45BB6CC
	public uint get_TokenID() { }

	[CompilerGenerated]
	// RVA: 0x45BB6D4 Offset: 0x45BB6D4 VA: 0x45BB6D4
	private void set_TokenID(uint value) { }

	[CompilerGenerated]
	// RVA: 0x45BB6DC Offset: 0x45BB6DC VA: 0x45BB6DC
	public bool get_HasSpecialToken() { }

	[CompilerGenerated]
	// RVA: 0x45BB6E4 Offset: 0x45BB6E4 VA: 0x45BB6E4
	private void set_HasSpecialToken(bool value) { }

	[CompilerGenerated]
	// RVA: 0x45BB6EC Offset: 0x45BB6EC VA: 0x45BB6EC
	public bool get_FinishAllTokens() { }

	[CompilerGenerated]
	// RVA: 0x45BB6F4 Offset: 0x45BB6F4 VA: 0x45BB6F4
	private void set_FinishAllTokens(bool value) { }

	[CompilerGenerated]
	// RVA: 0x45BB6FC Offset: 0x45BB6FC VA: 0x45BB6FC
	public uint get_GuaranteedDrop() { }

	[CompilerGenerated]
	// RVA: 0x45BB704 Offset: 0x45BB704 VA: 0x45BB704
	private void set_GuaranteedDrop(uint value) { }

	// RVA: 0x45BB70C Offset: 0x45BB70C VA: 0x45BB70C Slot: 5
	public override void UpdateByGachaResult(CSLotteryRes gachaResult, UIModelGacha.GachaDrawType drawType = 0) { }

	// RVA: 0x45BB9D8 Offset: 0x45BB9D8 VA: 0x45BB9D8
	public void AddCompletionGiftedCdtValues(uint[] cdtValues) { }

	// RVA: 0x45BC014 Offset: 0x45BC014 VA: 0x45BC014
	public bool IsCompletionGifted(uint cdtValue) { }

	// RVA: 0x45BBADC Offset: 0x45BBADC VA: 0x45BBADC
	private HashSet<uint> GetGiftedCdtValues() { }

	// RVA: 0x45BBCE8 Offset: 0x45BBCE8 VA: 0x45BBCE8
	private void SaveGiftedCdtValues() { }

	// RVA: 0x45BC12C Offset: 0x45BC12C VA: 0x45BC12C
	private string GetGiftedCdtValuesKey() { }

	// RVA: 0x45BC28C Offset: 0x45BC28C VA: 0x45BC28C Slot: 7
	protected override void OnProcessDescData(GachaDesc gachaRes) { }

	// RVA: 0x45BC4C4 Offset: 0x45BC4C4 VA: 0x45BC4C4 Slot: 6
	protected override void ProcessSuperGrandPrize() { }

	// RVA: 0x45BC9EC Offset: 0x45BC9EC VA: 0x45BC9EC Slot: 4
	protected override void OnUpdateInfoData() { }

	// RVA: 0x45BCAB4 Offset: 0x45BCAB4 VA: 0x45BCAB4
	public void ResetState() { }

	// RVA: 0x45BB79C Offset: 0x45BB79C VA: 0x45BB79C
	private void UpdateTokenNumByDrawResult(CSLotteryRes gachaResult) { }

	// RVA: 0x45BCB0C Offset: 0x45BCB0C VA: 0x45BCB0C
	public void .ctor() { }

	// RVA: 0x45BCB14 Offset: 0x45BCB14 VA: 0x45BCB14
	public void <>iFixBaseProxy_UpdateByGachaResult(CSLotteryRes P0, UIModelGacha.GachaDrawType P1) { }

	// RVA: 0x45BCB18 Offset: 0x45BCB18 VA: 0x45BCB18
	public void <>iFixBaseProxy_OnProcessDescData(GachaDesc P0) { }

	// RVA: 0x45BCB78 Offset: 0x45BCB78 VA: 0x45BCB78
	public void <>iFixBaseProxy_ProcessSuperGrandPrize() { }

	// RVA: 0x45BCB7C Offset: 0x45BCB7C VA: 0x45BCB7C
	public void <>iFixBaseProxy_OnUpdateInfoData() { }
}
