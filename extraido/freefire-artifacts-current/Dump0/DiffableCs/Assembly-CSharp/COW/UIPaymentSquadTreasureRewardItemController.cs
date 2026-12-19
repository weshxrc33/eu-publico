// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentSquadTreasureRewardItemController : UIBaseController // TypeDefIndex: 16809
{

	// Fields
	private UIPaymentSquadTreasureRewardItemView m_View; // 0xB0
	private UIStandardItemMiniController m_ItemCtrl; // 0xB8
	private UIStandardItemMAXBController m_BubbleItemCtrl; // 0xC0
	private SquadTreasureAwardDesc m_AwardDesc; // 0xC8
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0xD0
	private GameObject m_VFXObj; // 0xD8
	private ResourceID m_VFXResId; // 0xE0

	// Methods

	// RVA: 0x1F493C0 Offset: 0x1F493C0 VA: 0x1F493C0
	public static ResourceID GetResourceID() { }

	// RVA: 0x1F49474 Offset: 0x1F49474 VA: 0x1F49474 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1F497A8 Offset: 0x1F497A8 VA: 0x1F497A8 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1F49940 Offset: 0x1F49940 VA: 0x1F49940
	public void SetViewData(SquadTreasureAwardDesc awardDesc, int index) { }

	// RVA: 0x1F49C98 Offset: 0x1F49C98 VA: 0x1F49C98
	public void UpdateRewardProgress(uint progress) { }

	// RVA: 0x1F4A378 Offset: 0x1F4A378 VA: 0x1F4A378
	public void UpdateRewardTeamNumberVFX(uint progress) { }

	// RVA: 0x1F4A45C Offset: 0x1F4A45C VA: 0x1F4A45C
	private void OnBtnClaimClick() { }

	// RVA: 0x1F4A668 Offset: 0x1F4A668 VA: 0x1F4A668
	private void OnBtnItemClick() { }

	// RVA: 0x1F4A028 Offset: 0x1F4A028 VA: 0x1F4A028
	private void RefreshBubble() { }

	// RVA: 0x1F4A238 Offset: 0x1F4A238 VA: 0x1F4A238
	private void RefreshBigAwardBubbleVFX() { }

	// RVA: 0x1F4A2CC Offset: 0x1F4A2CC VA: 0x1F4A2CC
	private void RefreshBigAwardBGVFX() { }

	// RVA: 0x1F4A9C8 Offset: 0x1F4A9C8 VA: 0x1F4A9C8
	private void InstantVFXObj() { }

	// RVA: 0x1F49814 Offset: 0x1F49814 VA: 0x1F49814
	private void DestroyVFXObj() { }

	// RVA: 0x1F4AC94 Offset: 0x1F4AC94 VA: 0x1F4AC94
	private void ChangeVFXObjActive(bool active) { }

	// RVA: 0x1F4AD88 Offset: 0x1F4AD88 VA: 0x1F4AD88
	public void .ctor() { }

	// RVA: 0x1F4AE64 Offset: 0x1F4AE64 VA: 0x1F4AE64
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1F4AE6C Offset: 0x1F4AE6C VA: 0x1F4AE6C
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBigAwardBGVFXType // TypeDefIndex: 16808
{

	// Fields
	public int value__; // 0x0
	public const UIPaymentSquadTreasureRewardItemController.EBigAwardBGVFXType False = 0;
	public const UIPaymentSquadTreasureRewardItemController.EBigAwardBGVFXType True = 1;
}
