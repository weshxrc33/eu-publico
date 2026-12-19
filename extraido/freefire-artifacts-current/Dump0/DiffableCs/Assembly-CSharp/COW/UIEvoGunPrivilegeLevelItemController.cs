// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIEvoGunPrivilegeLevelItemController : UIBaseController // TypeDefIndex: 16663
{

	// Fields
	private int m_PrivilegeItemStep; // 0xAC
	private int m_LevelSpacing; // 0xB0
	private const bool ShowFrame = false;
	private const float UnlockFeedbackDuration = 2;
	private UIEvoGunPrivilegeLevelItemView m_View; // 0xB8
	private readonly List<UIEvoGunPrivilegeItemController> m_ItemPool; // 0xC0
	private readonly List<float> m_ItemBaseX; // 0xC8
	private UIWidget m_LevelBadgeWidget; // 0xD0
	private bool m_IsNextLevel; // 0xD8
	private Coroutine m_UnlockFeedbackCoroutine; // 0xE0
	private float m_FrameBaseAlpha; // 0xE8
	private EvoGunPrivilegeLevelData m_Data; // 0xF0
	private int m_ActiveItemCount; // 0xF8
	private Action<UIEvoGunPrivilegeLevelItemController, UIEvoGunPrivilegeItemController> m_ClickHandler; // 0x100
	[CompilerGenerated]
	private int <RowHeight>k__BackingField; // 0x108

	// Properties
	public EvoGunPrivilegeLevelData Data { get; }
	public int RowHeight { get; set; }
	public Transform LevelAnchor { get; }
	public Transform BottomAnchor { get; }

	// Methods

	// RVA: 0x1E9CF18 Offset: 0x1E9CF18 VA: 0x1E9CF18
	public EvoGunPrivilegeLevelData get_Data() { }

	[CompilerGenerated]
	// RVA: 0x1E9CF70 Offset: 0x1E9CF70 VA: 0x1E9CF70
	public int get_RowHeight() { }

	[CompilerGenerated]
	// RVA: 0x1E9CF78 Offset: 0x1E9CF78 VA: 0x1E9CF78
	private void set_RowHeight(int value) { }

	// RVA: 0x1E9CF80 Offset: 0x1E9CF80 VA: 0x1E9CF80
	public Transform get_LevelAnchor() { }

	// RVA: 0x1E9CFE0 Offset: 0x1E9CFE0 VA: 0x1E9CFE0
	public Transform get_BottomAnchor() { }

	// RVA: 0x1E9D048 Offset: 0x1E9D048 VA: 0x1E9D048
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E9D0FC Offset: 0x1E9D0FC VA: 0x1E9D0FC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E9D5B4 Offset: 0x1E9D5B4 VA: 0x1E9D5B4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x1E9D850 Offset: 0x1E9D850 VA: 0x1E9D850
	public void SetData(EvoGunPrivilegeLevelData data, bool isEvoGun1, UIScrollView scrollView, Action<UIEvoGunPrivilegeLevelItemController, UIEvoGunPrivilegeItemController> clickHandler, int privilegeItemStep = 49, int levelSpacing = 8) { }

	// RVA: 0x1E9E0C8 Offset: 0x1E9E0C8 VA: 0x1E9E0C8
	public void SetLevelEffectState(bool isNextLevel) { }

	// RVA: 0x1E9E234 Offset: 0x1E9E234 VA: 0x1E9E234
	public void SetPreviewClaimState(bool isOwned, bool isCurrent) { }

	// RVA: 0x1E9E474 Offset: 0x1E9E474 VA: 0x1E9E474
	public void PlayUnlockFeedback() { }

	[IteratorStateMachine]
	// RVA: 0x1E9E5CC Offset: 0x1E9E5CC VA: 0x1E9E5CC
	private IEnumerator WaitForUnlockFeedback() { }

	// RVA: 0x1E9D6C0 Offset: 0x1E9D6C0 VA: 0x1E9D6C0
	private void StopUnlockFeedback() { }

	// RVA: 0x1E9E6A8 Offset: 0x1E9E6A8 VA: 0x1E9E6A8
	private void OnDisable() { }

	// RVA: 0x1E9E730 Offset: 0x1E9E730 VA: 0x1E9E730
	private void OnEnable() { }

	// RVA: 0x1E9E7A8 Offset: 0x1E9E7A8 VA: 0x1E9E7A8
	public UIEvoGunPrivilegeItemController FindItem(PrivilegeKey key) { }

	// RVA: 0x1E9E91C Offset: 0x1E9E91C VA: 0x1E9E91C
	public UIEvoGunPrivilegeItemController GetFirstItem() { }

	// RVA: 0x1E9E9C4 Offset: 0x1E9E9C4 VA: 0x1E9E9C4
	public void SetSelected(PrivilegeKey key, bool hasSelection) { }

	// RVA: 0x1E9EB80 Offset: 0x1E9EB80 VA: 0x1E9EB80
	public void ApplyArc(ref EvoGunPrivilegeArcContext context, float rowT, float rowArcX) { }

	// RVA: 0x1E9EE6C Offset: 0x1E9EE6C VA: 0x1E9EE6C
	private void SetArcOffsetX(float x) { }

	// RVA: 0x1E9EFB8 Offset: 0x1E9EFB8 VA: 0x1E9EFB8
	private void SetRowAlpha(float alpha) { }

	// RVA: 0x1E9F104 Offset: 0x1E9F104 VA: 0x1E9F104
	private static void SetWidgetAlpha(UIWidget widget, float alpha) { }

	// RVA: 0x1E9D38C Offset: 0x1E9D38C VA: 0x1E9D38C
	private void ResetVisualState() { }

	// RVA: 0x1E9DCC8 Offset: 0x1E9DCC8 VA: 0x1E9DCC8
	private void RefreshPrivilegeItems(EvoGunPrivilegeLevelData data, bool isEvoGun1, UIScrollView scrollView) { }

	// RVA: 0x1E9F478 Offset: 0x1E9F478 VA: 0x1E9F478
	public void RelayoutPrivilegeGrid() { }

	// RVA: 0x1E9F234 Offset: 0x1E9F234 VA: 0x1E9F234
	private UIEvoGunPrivilegeItemController GetOrCreateItem(int index) { }

	// RVA: 0x1E9F788 Offset: 0x1E9F788 VA: 0x1E9F788
	private void OnPrivilegeItemClick(UIEvoGunPrivilegeItemController itemController) { }

	// RVA: 0x1E9F80C Offset: 0x1E9F80C VA: 0x1E9F80C
	public void .ctor() { }

	// RVA: 0x1E9F930 Offset: 0x1E9F930 VA: 0x1E9F930
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1E9F938 Offset: 0x1E9F938 VA: 0x1E9F938
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <WaitForUnlockFeedback>d__31 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 16662
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIEvoGunPrivilegeLevelItemController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x1E9E67C Offset: 0x1E9E67C VA: 0x1E9E67C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x1E9F940 Offset: 0x1E9F940 VA: 0x1E9F940 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x1E9F944 Offset: 0x1E9F944 VA: 0x1E9F944 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x1E9FA24 Offset: 0x1E9FA24 VA: 0x1E9FA24 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x1E9FA2C Offset: 0x1E9FA2C VA: 0x1E9FA2C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x1E9FA6C Offset: 0x1E9FA6C VA: 0x1E9FA6C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
