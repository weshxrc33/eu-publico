// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponSkinUpgraderRewardWndController : UIPopupWindowController // TypeDefIndex: 23885
{

	// Fields
	private UIWeaponSkinUpgraderRewardWndView m_View; // 0xF0
	private WeaponSkinData m_WeaponSkinData; // 0xF8
	private List<int> m_Features; // 0x100
	private List<uint> m_RewardItemIds; // 0x108
	private int m_CurRewardIdx; // 0x110
	private uint m_AutoCloseDC; // 0x114
	private bool m_HasABNotReadyItem; // 0x118

	// Methods

	// RVA: 0x4183BFC Offset: 0x4183BFC VA: 0x4183BFC
	public static ResourceID GetResourceID() { }

	// RVA: 0x4183CA8 Offset: 0x4183CA8 VA: 0x4183CA8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4183F04 Offset: 0x4183F04 VA: 0x4183F04 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x418406C Offset: 0x418406C VA: 0x418406C Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x4184158 Offset: 0x4184158 VA: 0x4184158
	public void SetRewardsData(WeaponSkinData data, List<int> features, List<uint> itemIds) { }

	// RVA: 0x4184290 Offset: 0x4184290 VA: 0x4184290
	private void ShowRewardsView() { }

	// RVA: 0x4184C94 Offset: 0x4184C94 VA: 0x4184C94
	private void ShowRewardFeatureView(WeaponSkinFeature feature) { }

	// RVA: 0x41843AC Offset: 0x41843AC VA: 0x41843AC
	private void SetUIVisible(bool flag) { }

	// RVA: 0x4184EC0 Offset: 0x4184EC0 VA: 0x4184EC0
	private void OnCommonEquipResult(UiCollectionCommonUpdateContext ctx) { }

	// RVA: 0x41850D8 Offset: 0x41850D8 VA: 0x41850D8
	private void OnEquipSuccess(bool isTipShow = true) { }

	// RVA: 0x4185148 Offset: 0x4185148 VA: 0x4185148
	private void OnEquipFail() { }

	// RVA: 0x41851B0 Offset: 0x41851B0 VA: 0x41851B0
	private void AutoClose(bool showTip = false, bool equipSuccess = true) { }

	// RVA: 0x4184410 Offset: 0x4184410 VA: 0x4184410
	private void CheckFastEquip() { }

	// RVA: 0x41858C4 Offset: 0x41858C4 VA: 0x41858C4
	private bool CheckItemABReady(uint itemID) { }

	// RVA: 0x41859D0 Offset: 0x41859D0 VA: 0x41859D0 Slot: 70
	public override bool ClosedByEsc() { }

	// RVA: 0x4185A2C Offset: 0x4185A2C VA: 0x4185A2C
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x4185B0C Offset: 0x4185B0C VA: 0x4185B0C
	private void <ShowRewardFeatureView>b__13_0() { }

	// RVA: 0x4185B1C Offset: 0x4185B1C VA: 0x4185B1C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x4185B24 Offset: 0x4185B24 VA: 0x4185B24
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x4185B2C Offset: 0x4185B2C VA: 0x4185B2C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x4185B34 Offset: 0x4185B34 VA: 0x4185B34
	public bool <>iFixBaseProxy_ClosedByEsc() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 23884
{

	// Fields
	public uint skinId; // 0x10

	// Methods

	// RVA: 0x418587C Offset: 0x418587C VA: 0x418587C
	public void .ctor() { }

	// RVA: 0x4185B3C Offset: 0x4185B3C VA: 0x4185B3C
	internal void <AutoClose>b__0() { }
}
