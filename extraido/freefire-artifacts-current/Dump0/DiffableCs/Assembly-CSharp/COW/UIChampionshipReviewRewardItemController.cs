// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIChampionshipReviewRewardItemController : UIEasyListItemController // TypeDefIndex: 16162
{

	// Fields
	private UIChampionshipReviewRewardItemView m_View; // 0xC8
	private ChampionshipScoreRewardDesc m_AwardData; // 0xD0
	private List<UIStandardItemMiniController> m_RewardCtrlCache; // 0xD8
	private Dictionary<uint, string> m_CupIconDict; // 0xE0
	private Dictionary<uint, GameObject> m_BGDict; // 0xE8
	private UIModelChampionship m_ModelChampionship; // 0xF0
	private uint m_ChampionshipType; // 0xF8
	private ChampionshipSettingDesc m_ChampionshipSetting; // 0x100
	private uint m_LocalSize; // 0x108

	// Methods

	// RVA: 0x1C66CD8 Offset: 0x1C66CD8 VA: 0x1C66CD8
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C66D7C Offset: 0x1C66D7C VA: 0x1C66D7C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C670A0 Offset: 0x1C670A0 VA: 0x1C670A0 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1C671B0 Offset: 0x1C671B0 VA: 0x1C671B0
	private void RefreshView() { }

	// RVA: 0x1C6734C Offset: 0x1C6734C VA: 0x1C6734C
	private void RefreshRewardList() { }

	// RVA: 0x1C676F0 Offset: 0x1C676F0 VA: 0x1C676F0
	private void RefreshLevel() { }

	// RVA: 0x1C67C0C Offset: 0x1C67C0C VA: 0x1C67C0C
	private void HighLightBg() { }

	// RVA: 0x1C67220 Offset: 0x1C67220 VA: 0x1C67220
	private void HideUI() { }

	// RVA: 0x1C67D00 Offset: 0x1C67D00 VA: 0x1C67D00
	public void .ctor() { }

	// RVA: 0x1C67E74 Offset: 0x1C67E74 VA: 0x1C67E74
	public void <>iFixBaseProxy_OnUIInit() { }
}
