// Dll : Assembly-CSharp.dll
// Namespace: COW
public class CommonRewardWndStyleLevelUpController : CommonRewardWindowStyleBaseController // TypeDefIndex: 16222
{

	// Fields
	private CommonRewardWnd_BGStyle_LevelUpView m_View; // 0xD8
	private uint m_NewLevel; // 0xE0
	private List<UISprite> m_UnlockSys; // 0xE8
	private CommonRewardItemInfo m_ItemInfo; // 0xF0
	private int m_GuestLevelLimit; // 0xF8
	private int m_NormalLevelLimit; // 0xFC

	// Methods

	// RVA: 0x1C8C2FC Offset: 0x1C8C2FC VA: 0x1C8C2FC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C8C3A0 Offset: 0x1C8C3A0 VA: 0x1C8C3A0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C8C640 Offset: 0x1C8C640 VA: 0x1C8C640 Slot: 68
	public override void OnNavigationBack() { }

	// RVA: 0x1C8C6B4 Offset: 0x1C8C6B4 VA: 0x1C8C6B4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C8C718 Offset: 0x1C8C718 VA: 0x1C8C718
	public void OriginUICloseDo() { }

	// RVA: 0x1C8CB7C Offset: 0x1C8CB7C VA: 0x1C8CB7C
	private void TryRefreshNewbieRecommendWeapon() { }

	// RVA: 0x1C8CC34 Offset: 0x1C8CC34 VA: 0x1C8CC34 Slot: 56
	public override void GetRewardGridPosAndPivot(out Vector3 pos, out Nullable<UIWidget.Pivot> pivot) { }

	// RVA: 0x1C8CD14 Offset: 0x1C8CD14 VA: 0x1C8CD14 Slot: 59
	public override void SetUserData(object userData) { }

	[IteratorStateMachine]
	// RVA: 0x1C8C598 Offset: 0x1C8C598 VA: 0x1C8C598
	private IEnumerator RewardContainerTween() { }

	// RVA: 0x1C8CF18 Offset: 0x1C8CF18 VA: 0x1C8CF18
	private void ShowLevelView() { }

	// RVA: 0x1C8D10C Offset: 0x1C8D10C VA: 0x1C8D10C
	private void ShowLabelView() { }

	// RVA: 0x1C8CA8C Offset: 0x1C8CA8C VA: 0x1C8CA8C
	private void TryUpdateWeaponData() { }

	// RVA: 0x1C8C780 Offset: 0x1C8C780 VA: 0x1C8C780
	private void TryShowNextPopup() { }

	// RVA: 0x1C8D18C Offset: 0x1C8D18C VA: 0x1C8D18C
	private bool IsAvatarGachaFeatureShow() { }

	// RVA: 0x1C8D428 Offset: 0x1C8D428 VA: 0x1C8D428
	private void AvatarGachaFeatureDo() { }

	// RVA: 0x1C8D64C Offset: 0x1C8D64C VA: 0x1C8D64C
	private bool IsNextLevelAnnounceShow() { }

	// RVA: 0x1C8D6FC Offset: 0x1C8D6FC VA: 0x1C8D6FC
	private void NextLevelAnnounceDo() { }

	// RVA: 0x1C8D934 Offset: 0x1C8D934 VA: 0x1C8D934
	private bool IsGrowthFundAnnounceShow() { }

	// RVA: 0x1C8DA54 Offset: 0x1C8DA54 VA: 0x1C8DA54
	private void GrowthFundAnnounceDo() { }

	// RVA: 0x1C8DC3C Offset: 0x1C8DC3C VA: 0x1C8DC3C
	private bool IsBindAccountShow() { }

	// RVA: 0x1C8DDEC Offset: 0x1C8DDEC VA: 0x1C8DDEC
	private void BindAccountDo() { }

	// RVA: 0x1C8DD44 Offset: 0x1C8DD44 VA: 0x1C8DD44
	private bool IsGuest() { }

	// RVA: 0x1C8DFD0 Offset: 0x1C8DFD0 VA: 0x1C8DFD0
	public void .ctor() { }

	// RVA: 0x1C8E068 Offset: 0x1C8E068 VA: 0x1C8E068
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C8E06C Offset: 0x1C8E06C VA: 0x1C8E06C
	public void <>iFixBaseProxy_OnNavigationBack() { }

	// RVA: 0x1C8E0C0 Offset: 0x1C8E0C0 VA: 0x1C8E0C0
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C8E0C8 Offset: 0x1C8E0C8 VA: 0x1C8E0C8
	public void <>iFixBaseProxy_GetRewardGridPosAndPivot(out Vector3 P0, out Nullable<UIWidget.Pivot> P1) { }

	// RVA: 0x1C8E14C Offset: 0x1C8E14C VA: 0x1C8E14C
	public void <>iFixBaseProxy_SetUserData(object P0) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RewardContainerTween>d__11 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16221
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public CommonRewardWndStyleLevelUpController <>4__this; // 0x20
	private UICommonRewardWndController <parent>5__2; // 0x28
	private double <animLength>5__3; // 0x30
	private float <breakTimer>5__4; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1C8D160 Offset: 0x1C8D160 VA: 0x1C8D160
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1C8E150 Offset: 0x1C8E150 VA: 0x1C8E150 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1C8E154 Offset: 0x1C8E154 VA: 0x1C8E154 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1C8E480 Offset: 0x1C8E480 VA: 0x1C8E480 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1C8E488 Offset: 0x1C8E488 VA: 0x1C8E488 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1C8E4C8 Offset: 0x1C8E4C8 VA: 0x1C8E4C8 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
