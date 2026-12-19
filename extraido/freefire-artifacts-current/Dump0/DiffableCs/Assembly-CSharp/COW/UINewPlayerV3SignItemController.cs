// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UINewPlayerV3SignItemController : UIBaseController // TypeDefIndex: 18122
{

	// Fields
	private UINewPlayerV3SignItemView m_View; // 0xB0
	private int m_Day; // 0xB8
	private UINewPlayerV3SignAwardItemController m_SignAwardItemCtrl; // 0xC0
	private UINewPlayerV3SignAwardItemController m_DailyBigAwardItemCtrl; // 0xC8
	private UIModelNewPlayerV3 m_ModelNewPlayer; // 0xD0

	// Properties
	public UINewPlayerV3SignItemController.EAttendanceStatus StateSign { get; }
	public EActivity.State StateDailyBigReward { get; }

	// Methods

	// RVA: 0x2648520 Offset: 0x2648520 VA: 0x2648520
	public UINewPlayerV3SignItemController.EAttendanceStatus get_StateSign() { }

	// RVA: 0x2648708 Offset: 0x2648708 VA: 0x2648708
	public EActivity.State get_StateDailyBigReward() { }

	// RVA: 0x2648900 Offset: 0x2648900 VA: 0x2648900
	public static ResourceID GetResourceID() { }

	// RVA: 0x26489AC Offset: 0x26489AC VA: 0x26489AC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2648C98 Offset: 0x2648C98 VA: 0x2648C98 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x2648CFC Offset: 0x2648CFC VA: 0x2648CFC Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x2648D60 Offset: 0x2648D60 VA: 0x2648D60 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x264766C Offset: 0x264766C VA: 0x264766C
	public void SetViewData(int day) { }

	// RVA: 0x2648DC4 Offset: 0x2648DC4 VA: 0x2648DC4
	private void RefreshView() { }

	// RVA: 0x2648E5C Offset: 0x2648E5C VA: 0x2648E5C
	private void LoadStaticContent() { }

	// RVA: 0x2649284 Offset: 0x2649284 VA: 0x2649284
	private void RefreshDynamicContent() { }

	// RVA: 0x2649434 Offset: 0x2649434 VA: 0x2649434
	private void RefreshSignDynamicContent() { }

	// RVA: 0x2649630 Offset: 0x2649630 VA: 0x2649630
	private void RefreshDailyBigRewardDynamicContent() { }

	// RVA: 0x26492EC Offset: 0x26492EC VA: 0x26492EC
	private BaseItemInfo GetBaseItemInfo(UINewPlayerV3SignItemController.EAwardType type) { }

	// RVA: 0x26497D0 Offset: 0x26497D0 VA: 0x26497D0
	private void OnClaimSignAwardBtnClick() { }

	// RVA: 0x26498F8 Offset: 0x26498F8 VA: 0x26498F8
	private void OnClaimDailyBigRewardBtnClick() { }

	// RVA: 0x2649A84 Offset: 0x2649A84 VA: 0x2649A84
	public void .ctor() { }

	// RVA: 0x2649B0C Offset: 0x2649B0C VA: 0x2649B0C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2649B14 Offset: 0x2649B14 VA: 0x2649B14
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x2649B1C Offset: 0x2649B1C VA: 0x2649B1C
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x2649B24 Offset: 0x2649B24 VA: 0x2649B24
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAttendanceStatus // TypeDefIndex: 18120
{

	// Fields
	public int value__; // 0x0
	public const UINewPlayerV3SignItemController.EAttendanceStatus UnStarted = 0;
	public const UINewPlayerV3SignItemController.EAttendanceStatus Award = 1;
	public const UINewPlayerV3SignItemController.EAttendanceStatus Claimed = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EAwardType // TypeDefIndex: 18121
{

	// Fields
	public int value__; // 0x0
	public const UINewPlayerV3SignItemController.EAwardType None = 0;
	public const UINewPlayerV3SignItemController.EAwardType SignAward = 1;
	public const UINewPlayerV3SignItemController.EAwardType DailyBigReward = 2;
}
