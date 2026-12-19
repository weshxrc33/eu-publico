// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIGachaIchisOverviewItemController : UIBaseController // TypeDefIndex: 17136
{

	// Fields
	private const string PROGRESS_FG_SPRITE_01 = "FF_UI_Ichis_Normal_Popup_bar01";
	private const string PROGRESS_FG_SPRITE_02 = "FF_UI_Ichis_Normal_Popup_bar02";
	private const string PROGRESS_FG_SPRITE_03 = "FF_UI_Ichis_Normal_Popup_bar03";
	private static readonly Color SOLD_OUT_LABEL_COLOR; // 0x0
	private static readonly Color AVAILABLE_LABEL_COLOR; // 0x10
	private UIGachaIchisOverviewItemView m_View; // 0xB0
	private IchisOverviewTierData m_Data; // 0xB8
	private List<UIGachaIchisOverviewAwardItemController> m_RewardCtrls; // 0xC0
	private bool m_IsRewardVisible; // 0xC8

	// Methods

	// RVA: 0x20DD95C Offset: 0x20DD95C VA: 0x20DD95C
	public static ResourceID GetResourceID() { }

	// RVA: 0x20DDA10 Offset: 0x20DDA10 VA: 0x20DDA10 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x20DDBAC Offset: 0x20DDBAC VA: 0x20DDBAC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x20DDC5C Offset: 0x20DDC5C VA: 0x20DDC5C
	public void SetData(IchisOverviewTierData data) { }

	// RVA: 0x20DDFE0 Offset: 0x20DDFE0 VA: 0x20DDFE0
	public void SetRewardVisible(bool visible) { }

	// RVA: 0x20DDCD4 Offset: 0x20DDCD4 VA: 0x20DDCD4
	private void RefreshView() { }

	// RVA: 0x20DE118 Offset: 0x20DE118 VA: 0x20DE118
	private void RefreshTierIcon() { }

	// RVA: 0x20DE294 Offset: 0x20DE294 VA: 0x20DE294
	private void RefreshProgressSprite() { }

	// RVA: 0x20DE3D4 Offset: 0x20DE3D4 VA: 0x20DE3D4
	private void CreateRewardItems() { }

	// RVA: 0x20DE6A0 Offset: 0x20DE6A0 VA: 0x20DE6A0
	private void ResizeAwardCollider() { }

	// RVA: 0x20DE860 Offset: 0x20DE860 VA: 0x20DE860
	public void .ctor() { }

	// RVA: 0x20DE918 Offset: 0x20DE918 VA: 0x20DE918
	private static void .cctor() { }

	// RVA: 0x20DE974 Offset: 0x20DE974 VA: 0x20DE974
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x20DE97C Offset: 0x20DE97C VA: 0x20DE97C
	public void <>iFixBaseProxy_OnUIDestory() { }
}
