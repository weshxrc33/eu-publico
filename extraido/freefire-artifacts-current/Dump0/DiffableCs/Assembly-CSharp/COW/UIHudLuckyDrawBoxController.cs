// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHudLuckyDrawBoxController : UIBaseController // TypeDefIndex: 21628
{

	// Fields
	private const string TITLEGUIDEKEY = "TITLEGUIDEKEY";
	private const string BUYITEMGUIDEKEY = "BUYITEMGUIDEKEY";
	private Color LEVEL2TAGCOLOR; // 0xAC
	private Color LEVEL3TAGCOLOR; // 0xBC
	private const uint ITEMCOUNT = 5;
	private UIHudLuckyDrawBoxView m_View; // 0xD0
	private LevelLuckyDrawBox m_Box; // 0xD8
	private UIInGameScene m_InGameScene; // 0xE0
	private List<UIHudLuckyDrawBoxItemController> m_Items; // 0xE8
	private uint m_RefreshPrice; // 0xF0
	private uint m_BuyPirce; // 0xF4
	private uint m_Seconds; // 0xF8
	private uint m_Min; // 0xFC
	private uint m_Second; // 0x100
	private string m_LabelUpdate; // 0x108
	private uint m_EndTime; // 0x110
	private uint m_TimeLength; // 0x114
	private MutableString m_Timer; // 0x118

	// Methods

	// RVA: 0x36D2750 Offset: 0x36D2750 VA: 0x36D2750
	public static ResourceID GetResourceID() { }

	// RVA: 0x36D27FC Offset: 0x36D27FC VA: 0x36D27FC Slot: 13
	public override bool IsSuspendingEnabled() { }

	// RVA: 0x36D2964 Offset: 0x36D2964 VA: 0x36D2964 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x36D3368 Offset: 0x36D3368 VA: 0x36D3368 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x36D3178 Offset: 0x36D3178 VA: 0x36D3178
	private void InitItems() { }

	// RVA: 0x36D34D8 Offset: 0x36D34D8 VA: 0x36D34D8
	private void TryShowGuide() { }

	// RVA: 0x36D3898 Offset: 0x36D3898 VA: 0x36D3898 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x36D39EC Offset: 0x36D39EC VA: 0x36D39EC
	private void TryHideGuide() { }

	// RVA: 0x36D3ACC Offset: 0x36D3ACC VA: 0x36D3ACC
	public void SetViewData(LevelLuckyDrawBox box) { }

	// RVA: 0x36D3C98 Offset: 0x36D3C98 VA: 0x36D3C98
	private void OnSetViewData() { }

	// RVA: 0x36D4858 Offset: 0x36D4858 VA: 0x36D4858
	private void PlayVfx(GameObject vfx) { }

	// RVA: 0x36D4984 Offset: 0x36D4984 VA: 0x36D4984
	private void OnBuyBtnClick() { }

	// RVA: 0x36D4E90 Offset: 0x36D4E90 VA: 0x36D4E90
	private void OnRefreshBtnClick() { }

	// RVA: 0x36D51C8 Offset: 0x36D51C8 VA: 0x36D51C8
	private void OnCloseBtnClick() { }

	// RVA: 0x36D52FC Offset: 0x36D52FC VA: 0x36D52FC
	private static void AppendMinOrSec(StringBuilder sb, uint min) { }

	// RVA: 0x36D53A0 Offset: 0x36D53A0 VA: 0x36D53A0
	private void Update() { }

	// RVA: 0x36D5504 Offset: 0x36D5504 VA: 0x36D5504
	private void RefreshCountDown() { }

	// RVA: 0x36D3D60 Offset: 0x36D3D60 VA: 0x36D3D60
	private void RefreshLevel() { }

	// RVA: 0x36D452C Offset: 0x36D452C VA: 0x36D452C
	private void RefreshItems() { }

	// RVA: 0x36D41A0 Offset: 0x36D41A0 VA: 0x36D41A0
	private void RefreshPrice() { }

	// RVA: 0x36D4D40 Offset: 0x36D4D40 VA: 0x36D4D40
	private void RefreshBuyButtonState() { }

	// RVA: 0x36D5E70 Offset: 0x36D5E70 VA: 0x36D5E70
	private void OnClose(uint boxID) { }

	// RVA: 0x36D5F74 Offset: 0x36D5F74 VA: 0x36D5F74
	private void OnForceClose() { }

	// RVA: 0x36D5FD4 Offset: 0x36D5FD4 VA: 0x36D5FD4
	private bool OnEscapeClick() { }

	// RVA: 0x36D605C Offset: 0x36D605C VA: 0x36D605C
	private void OnLevelUp(uint boxID) { }

	// RVA: 0x36D6190 Offset: 0x36D6190 VA: 0x36D6190
	private void OnRefresh(uint boxID, uint id1) { }

	// RVA: 0x36D62B8 Offset: 0x36D62B8 VA: 0x36D62B8
	private void OnGuideBuy() { }

	// RVA: 0x36D63C0 Offset: 0x36D63C0 VA: 0x36D63C0
	private void OnPlayerDead(Player ctx) { }

	// RVA: 0x36D64F0 Offset: 0x36D64F0 VA: 0x36D64F0
	private void OnPlayerKnockDown(PlayerKnockdownContext ctx) { }

	// RVA: 0x36D6658 Offset: 0x36D6658 VA: 0x36D6658
	private void OnTokenChanged(int data) { }

	// RVA: 0x36D5CDC Offset: 0x36D5CDC VA: 0x36D5CDC
	private void RefreshPriceLabelColorOnBoxRefresh() { }

	// RVA: 0x36D6740 Offset: 0x36D6740 VA: 0x36D6740
	private void RefreshPriceLabelColor(int tokenCount) { }

	// RVA: 0x36D6804 Offset: 0x36D6804 VA: 0x36D6804 Slot: 37
	protected override void SetControllerCursorEvent(Action OnShow, Action OnHideOrDestory) { }

	// RVA: 0x36D69FC Offset: 0x36D69FC VA: 0x36D69FC
	public void .ctor() { }

	// RVA: 0x36D6ACC Offset: 0x36D6ACC VA: 0x36D6ACC
	public bool <>iFixBaseProxy_IsSuspendingEnabled() { }

	// RVA: 0x36D6AD4 Offset: 0x36D6AD4 VA: 0x36D6AD4
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x36D6ADC Offset: 0x36D6ADC VA: 0x36D6ADC
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x36D6AE4 Offset: 0x36D6AE4 VA: 0x36D6AE4
	public void <>iFixBaseProxy_OnVisibilityChanged() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 21627
{

	// Fields
	public static readonly UIHudLuckyDrawBoxController.<>c <>9; // 0x0
	public static Action <>9__50_0; // 0x8
	public static Action <>9__50_1; // 0x10

	// Methods

	// RVA: 0x36D6AEC Offset: 0x36D6AEC VA: 0x36D6AEC
	private static void .cctor() { }

	// RVA: 0x36D6B50 Offset: 0x36D6B50 VA: 0x36D6B50
	public void .ctor() { }

	// RVA: 0x36D6B58 Offset: 0x36D6B58 VA: 0x36D6B58
	internal void <SetControllerCursorEvent>b__50_0() { }

	// RVA: 0x36D6BB0 Offset: 0x36D6BB0 VA: 0x36D6BB0
	internal void <SetControllerCursorEvent>b__50_1() { }
}
