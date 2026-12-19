// Dll : Assembly-CSharp.dll
// Namespace: COW.Gameplay.UGC
[AddComponentMenu("")]
public class UIHudResourceShopItemController : UIEasyListItemController // TypeDefIndex: 33515
{

	// Fields
	private UIHudResourceShopItemView m_View; // 0xC8
	private UGCResourceShopItem m_Data; // 0xD0
	private UGCResourceShopMetaData m_MetaData; // 0xD8
	private SceneEditResourceShopManager m_Manager; // 0xE0
	private UIModelSceneEdit m_ModelSceneEdit; // 0xE8
	private EUGCResourceShopTab m_MainTab; // 0xF0
	private int m_MainCategroy; // 0xF4
	private int m_SubCategory; // 0xF8
	private string m_SearchValue; // 0x100
	private int m_RecommendTypeId; // 0x108
	private int m_RecommendEventId; // 0x10C
	private BNOIPMIBMLF m_Game; // 0x110
	private float RequestCoolingStartTime; // 0x118
	private int m_TextureOriWidth; // 0x11C
	private int m_TextureOriHeight; // 0x120
	private const uint STATE_BG_COLOR1 = 535887825;
	private const uint STATE_LABEL_COLOR1 = 285200849;
	private const uint STATE_BG_COLOR2 = 279379967;
	private const uint STATE_LABEL_COLOR2 = 285191083;

	// Methods

	// RVA: 0x59A7224 Offset: 0x59A7224 VA: 0x59A7224
	public static ResourceID GetResourceID() { }

	// RVA: 0x59A72D0 Offset: 0x59A72D0 VA: 0x59A72D0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x59A76E0 Offset: 0x59A76E0 VA: 0x59A76E0
	public void SetItemIndex(int index) { }

	// RVA: 0x59A7748 Offset: 0x59A7748 VA: 0x59A7748 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x59A7D40 Offset: 0x59A7D40 VA: 0x59A7D40
	private void UpdateShopStatus() { }

	// RVA: 0x59A7F38 Offset: 0x59A7F38 VA: 0x59A7F38
	private void UpdateStateBtn() { }

	// RVA: 0x59A8554 Offset: 0x59A8554 VA: 0x59A8554
	private void OnDetailBtnClick() { }

	// RVA: 0x59A87E0 Offset: 0x59A87E0 VA: 0x59A87E0
	public void OnExposure(HashSet<string> exposedKeys) { }

	// RVA: 0x59A89AC Offset: 0x59A89AC VA: 0x59A89AC
	private void TryLogPurchase() { }

	// RVA: 0x59A8B14 Offset: 0x59A8B14 VA: 0x59A8B14
	private void OnStatusBtnClicked() { }

	// RVA: 0x59A8D98 Offset: 0x59A8D98 VA: 0x59A8D98
	private void OnStateBtnClicked() { }

	// RVA: 0x59A94E4 Offset: 0x59A94E4 VA: 0x59A94E4
	private void UpdateState(ulong resourceId) { }

	// RVA: 0x59A9574 Offset: 0x59A9574 VA: 0x59A9574
	public void .ctor() { }

	// RVA: 0x59A957C Offset: 0x59A957C VA: 0x59A957C
	public void <>iFixBaseProxy_OnUIInit() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass29_0 // TypeDefIndex: 33514
{

	// Fields
	public UIHudResourceShopItemController <>4__this; // 0x10
	public ulong resourceId; // 0x18

	// Methods

	// RVA: 0x59A94DC Offset: 0x59A94DC VA: 0x59A94DC
	public void .ctor() { }

	// RVA: 0x59A9584 Offset: 0x59A9584 VA: 0x59A9584
	internal void <OnStateBtnClicked>b__0() { }

	// RVA: 0x59A95B4 Offset: 0x59A95B4 VA: 0x59A95B4
	internal void <OnStateBtnClicked>b__1() { }
}
