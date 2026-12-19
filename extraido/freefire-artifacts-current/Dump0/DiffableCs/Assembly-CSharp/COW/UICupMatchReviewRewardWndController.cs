// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UICupMatchReviewRewardWndController : UIPopupWindowController, IUIModelDataChangeObserver // TypeDefIndex: 16364
{

	// Fields
	private UICupMatchReviewRewardWndView m_View; // 0xF0
	private UIModelCupMatch m_ModelCupMatch; // 0xF8
	private int m_CupMatchKey; // 0x100
	private uint m_CupMatchType; // 0x104
	private uint m_CupMatchID; // 0x108
	private List<GameObject> LeftRewards; // 0x110
	private List<GameObject> RightRewards; // 0x118
	private List<GameObject> CenterRewards; // 0x120
	private CupSettingDesc m_CupSettingDesc; // 0x128

	// Methods

	// RVA: 0x1D5DA0C Offset: 0x1D5DA0C VA: 0x1D5DA0C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1D5DAB0 Offset: 0x1D5DAB0 VA: 0x1D5DAB0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1D51BA8 Offset: 0x1D51BA8 VA: 0x1D51BA8
	public void SetData(int key) { }

	// RVA: 0x1D5E454 Offset: 0x1D5E454 VA: 0x1D5E454
	private void RefreshView() { }

	// RVA: 0x1D5ED58 Offset: 0x1D5ED58 VA: 0x1D5ED58
	private void RefreshChampionReward(List<GameObject> rewards, bool isTicket) { }

	// RVA: 0x1D5F11C Offset: 0x1D5F11C VA: 0x1D5F11C
	private void OnToggleChange() { }

	// RVA: 0x1D5F618 Offset: 0x1D5F618 VA: 0x1D5F618
	private void RefreshUseLabel(bool use) { }

	// RVA: 0x1D5FB90 Offset: 0x1D5FB90 VA: 0x1D5FB90 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1D5FD44 Offset: 0x1D5FD44 VA: 0x1D5FD44 Slot: 78
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x1D5FEDC Offset: 0x1D5FEDC VA: 0x1D5FEDC Slot: 79
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x1D5FF60 Offset: 0x1D5FF60 VA: 0x1D5FF60
	public void .ctor() { }

	// RVA: 0x1D60034 Offset: 0x1D60034 VA: 0x1D60034
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1D6003C Offset: 0x1D6003C VA: 0x1D6003C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass15_0 // TypeDefIndex: 16363
{

	// Fields
	public UILabel label; // 0x10

	// Methods

	// RVA: 0x1D5FB88 Offset: 0x1D5FB88 VA: 0x1D5FB88
	public void .ctor() { }

	// RVA: 0x1D60044 Offset: 0x1D60044 VA: 0x1D60044
	internal void <RefreshUseLabel>b__0(bool success, string iconName, bool hasPadding) { }
}
