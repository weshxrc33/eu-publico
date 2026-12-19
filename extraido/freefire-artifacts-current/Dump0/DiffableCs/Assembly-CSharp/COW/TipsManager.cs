// Dll : Assembly-CSharp.dll
// Namespace: COW
public class TipsManager : SingletonModule<TipsManager> // TypeDefIndex: 24505
{

	// Fields
	private Dictionary<int, int> m_TipsDataStore; // 0x18
	private Dictionary<int, List<ITipsDelegate>> m_TipsDelegates; // 0x20
	private Dictionary<string, CSVBaseData> m_ShowRuleDict; // 0x28
	private Dictionary<string, CSVBaseData> m_SpShowRuleDict; // 0x30
	private Dictionary<string, CSVBaseData> m_BubbleShowRuleDict; // 0x38

	// Methods

	// RVA: 0x44242F0 Offset: 0x44242F0 VA: 0x44242F0 Slot: 7
	protected override void OnInit() { }

	// RVA: 0x4424418 Offset: 0x4424418 VA: 0x4424418
	public void OnLogout() { }

	// RVA: 0x44244D4 Offset: 0x44244D4 VA: 0x44244D4
	public void CleanDelegateCache() { }

	// RVA: 0x4424598 Offset: 0x4424598 VA: 0x4424598 Slot: 8
	protected override void OnCleanup() { }

	// RVA: 0x44246B4 Offset: 0x44246B4 VA: 0x44246B4
	public void SetTipsNum(ETipsType type, int num) { }

	// RVA: 0x4424A2C Offset: 0x4424A2C VA: 0x4424A2C
	public TipsGoShowRuleData GetSettingDataByType(ETipsType tipsType) { }

	// RVA: 0x4424B7C Offset: 0x4424B7C VA: 0x4424B7C
	public bool CheckCanShowSPTip(ESpTipsType spTipType) { }

	// RVA: 0x4424CC4 Offset: 0x4424CC4 VA: 0x4424CC4
	private uint GetSpTipLevelLimit(ESpTipsType spTipType) { }

	// RVA: 0x4424D48 Offset: 0x4424D48 VA: 0x4424D48
	private SpTipsGoShowRuleData GetSpTipShowRuleData(ESpTipsType spTipType) { }

	// RVA: 0x4424E98 Offset: 0x4424E98 VA: 0x4424E98
	public int GetTipsNum(ETipsType type) { }

	// RVA: 0x442502C Offset: 0x442502C VA: 0x442502C
	public void AddTipsNum(ETipsType type, int num) { }

	// RVA: 0x44250B4 Offset: 0x44250B4 VA: 0x44250B4
	public void ClearTipsNum(ETipsType type) { }

	// RVA: 0x4425204 Offset: 0x4425204 VA: 0x4425204
	public void ClearTipsNumIncludeChild(ETipsType type) { }

	// RVA: 0x4425334 Offset: 0x4425334 VA: 0x4425334
	public void ClearParentTipsWithoutChild(ETipsType type) { }

	// RVA: 0x44256BC Offset: 0x44256BC VA: 0x44256BC
	public void RegisterTipsDelegate(ETipsType type, ITipsDelegate del) { }

	// RVA: 0x4425828 Offset: 0x4425828 VA: 0x4425828
	public void UnRegisterTipsDelegate(ETipsType type, ITipsDelegate del) { }

	// RVA: 0x44247DC Offset: 0x44247DC VA: 0x44247DC
	public void NotifyTipsChange(ETipsType type) { }

	// RVA: 0x442555C Offset: 0x442555C VA: 0x442555C
	private List<ITipsDelegate> GetDelegateList(ETipsType type) { }

	// RVA: 0x44258D8 Offset: 0x44258D8 VA: 0x44258D8
	public bool CheckCanShowBubble(EBubbleType bubbleType) { }

	// RVA: 0x4425A20 Offset: 0x4425A20 VA: 0x4425A20
	private uint GetBubbleLevelLimit(EBubbleType bubbleType) { }

	// RVA: 0x4425AA4 Offset: 0x4425AA4 VA: 0x4425AA4
	private BubbleShowRuleData GetBubbleShowRuleData(EBubbleType bubbleType) { }

	// RVA: 0x4425BF4 Offset: 0x4425BF4 VA: 0x4425BF4
	public void .ctor() { }
}
