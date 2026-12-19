// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIWeaponProficiencyController : UINavigationController, IEasyList, IUIModelDataChangeObserver // TypeDefIndex: 23824
{

	// Fields
	private UIWeaponProficiencyView m_View; // 0x128
	private UIModelWeaponProficiency m_ModelWeaponProficiency; // 0x130
	private UIModelCollection m_ModelCollection; // 0x138
	private UIModelInventory m_ModelInventory; // 0x140
	private UIModelWeaponPower m_ModelWeaponPower; // 0x148
	private uint m_CurrentPopMenuType; // 0x150
	private uint m_CurrentWeaponId; // 0x154
	private UIPopMenuSmallControler m_PickScreenPopMenu; // 0x158
	private UIWeaponProficiencyProgressBarV2Controller m_ProgressBarV2Ctrl; // 0x160
	private List<GameObject> m_GoVfxLevel; // 0x168
	private List<GameObject> m_GoVfx; // 0x170
	private List<GameObject> m_GoVfxUpgrade; // 0x178
	private GameObject m_GoVfxV2Upgrade; // 0x180
	private GameObject m_GoVfxV2; // 0x188
	private List<UIWeaponProficiencyProgressBarItemController> m_ProgressBarItem; // 0x190
	private GameObject m_PreviewWeaponObj; // 0x198
	private GameObject m_PreviewVfxObj; // 0x1A0
	private Coroutine m_RotateWeaponCoroutine; // 0x1A8
	private const float m_RotateRate = 0.5;
	private GameObject m_ItemCameraGo; // 0x1B0
	private Camera m_ItemCamera; // 0x1B8
	private float m_PreviewItemPosX; // 0x1C0
	private uint m_SkinId; // 0x1C4
	private UILeaderBoardTitleCommonController m_LeaderBoardTitleCommonController; // 0x1C8
	public static readonly List<Type> InterestedModels; // 0x0

	// Methods

	// RVA: 0x4122FBC Offset: 0x4122FBC VA: 0x4122FBC
	public static ResourceID GetResourceID() { }

	// RVA: 0x4123068 Offset: 0x4123068 VA: 0x4123068 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x4124B30 Offset: 0x4124B30 VA: 0x4124B30 Slot: 28
	protected override void OnUIOpen() { }

	// RVA: 0x4124C10 Offset: 0x4124C10 VA: 0x4124C10 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x4124D48 Offset: 0x4124D48 VA: 0x4124D48 Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x4124FD0 Offset: 0x4124FD0 VA: 0x4124FD0
	private void ShowUpgreadeVfx() { }

	// RVA: 0x41252B8 Offset: 0x41252B8 VA: 0x41252B8
	private void ShowV2UpgradeVfx() { }

	// RVA: 0x412537C Offset: 0x412537C VA: 0x412537C
	private void OnAnimEvent(string data) { }

	// RVA: 0x41254A0 Offset: 0x41254A0 VA: 0x41254A0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x41257AC Offset: 0x41257AC VA: 0x41257AC Slot: 79
	private void GCommon.IUIModelDataChangeObserver.OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x4125C2C Offset: 0x4125C2C VA: 0x4125C2C Slot: 80
	private uint GCommon.IUIModelDataChangeObserver.GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x4125CE4 Offset: 0x4125CE4 VA: 0x4125CE4 Slot: 77
	public UIEasyListItemController OpenItemController(Transform parent) { }

	// RVA: 0x4125DC4 Offset: 0x4125DC4 VA: 0x4125DC4 Slot: 78
	public void CloseItemController(UIEasyListItemController itemController) { }

	// RVA: 0x4125E34 Offset: 0x4125E34 VA: 0x4125E34 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x4126710 Offset: 0x4126710 VA: 0x4126710 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x4126780 Offset: 0x4126780 VA: 0x4126780
	public static void BeforeInit() { }

	// RVA: 0x41268A4 Offset: 0x41268A4 VA: 0x41268A4
	public void SetViewData(uint weaponId, bool setCurrentPopMenuTab = true) { }

	// RVA: 0x41269F0 Offset: 0x41269F0 VA: 0x41269F0
	public bool GetCanShowBtnJmpToWeaponLeaderboard() { }

	// RVA: 0x4124F50 Offset: 0x4124F50 VA: 0x4124F50
	public void RefreshView(bool IsResetPickItem = true) { }

	// RVA: 0x4127394 Offset: 0x4127394 VA: 0x4127394
	private void RefreshJmpToArmory() { }

	// RVA: 0x4127550 Offset: 0x4127550 VA: 0x4127550
	private void RefreshWeaponPower() { }

	// RVA: 0x4126ADC Offset: 0x4126ADC VA: 0x4126ADC
	private void RefreshTypeScreen() { }

	// RVA: 0x4127D80 Offset: 0x4127D80 VA: 0x4127D80
	private void RefreshRank() { }

	// RVA: 0x4127FC0 Offset: 0x4127FC0 VA: 0x4127FC0
	private void RefreshLevelUpButton() { }

	// RVA: 0x4128064 Offset: 0x4128064 VA: 0x4128064
	private int ComparePickItem(uint weaponIdX, uint weaponIdY) { }

	// RVA: 0x4127164 Offset: 0x4127164 VA: 0x4127164
	private void ResetWeaponPickItems() { }

	// RVA: 0x4128150 Offset: 0x4128150 VA: 0x4128150
	private void RefreshPin() { }

	// RVA: 0x4128250 Offset: 0x4128250 VA: 0x4128250
	private void RefreshProgressBar() { }

	// RVA: 0x4126C04 Offset: 0x4126C04 VA: 0x4126C04
	private void RefreshCenterWeapon() { }

	// RVA: 0x4129278 Offset: 0x4129278 VA: 0x4129278
	private void RefreshWeaponVfx() { }

	// RVA: 0x412977C Offset: 0x412977C VA: 0x412977C
	private void OnClickBtnJmpToArmory() { }

	// RVA: 0x4129A44 Offset: 0x4129A44 VA: 0x4129A44
	private void OnClickBtnJmpToWeaponLeaderboard() { }

	// RVA: 0x4129D8C Offset: 0x4129D8C VA: 0x4129D8C
	private void OnClickBtnPin() { }

	// RVA: 0x4129EEC Offset: 0x4129EEC VA: 0x4129EEC
	private void OnClickBtnShare() { }

	// RVA: 0x412A048 Offset: 0x412A048 VA: 0x412A048 Slot: 76
	protected override void OnHelpButtonClick() { }

	// RVA: 0x412A140 Offset: 0x412A140 VA: 0x412A140
	private void OnClickBtnLevelup() { }

	// RVA: 0x412A204 Offset: 0x412A204 VA: 0x412A204
	private void OnWeaponSelected(uint weaponId) { }

	// RVA: 0x412A364 Offset: 0x412A364 VA: 0x412A364
	private void OnTypeSelected(uint popMenuType) { }

	// RVA: 0x412A61C Offset: 0x412A61C VA: 0x412A61C
	private void OnRefreshEventTrigger(bool flag, bool flag1) { }

	// RVA: 0x412A6AC Offset: 0x412A6AC VA: 0x412A6AC
	private void OnChangeToV2Bar(uint changeWeaponId) { }

	// RVA: 0x4124A38 Offset: 0x4124A38 VA: 0x4124A38
	private void ChangeLayer(Transform transform, int layer) { }

	// RVA: 0x412746C Offset: 0x412746C VA: 0x412746C
	private bool CanJmpToArmory() { }

	// RVA: 0x4125EA4 Offset: 0x4125EA4 VA: 0x4125EA4
	private void SetShareBgView(bool shareView) { }

	// RVA: 0x4129180 Offset: 0x4129180 VA: 0x4129180
	private string GetValText(uint val) { }

	// RVA: 0x412A748 Offset: 0x412A748 VA: 0x412A748
	private void GenerateGameModeMenuData() { }

	// RVA: 0x412785C Offset: 0x412785C VA: 0x412785C
	private List<PopMenuData> GetPopMenuDataList() { }

	// RVA: 0x412A4D0 Offset: 0x412A4D0 VA: 0x412A4D0
	private uint GetDefaultWeaponIdByType(uint popMenuType) { }

	// RVA: 0x41259D0 Offset: 0x41259D0 VA: 0x41259D0
	private void PrepareProgressBar() { }

	// RVA: 0x4128820 Offset: 0x4128820 VA: 0x4128820
	private void Refresh3dWeapon(uint weaponId) { }

	// RVA: 0x412AA0C Offset: 0x412AA0C VA: 0x412AA0C
	protected void OnDraging(GameObject go, Vector2 delta) { }

	// RVA: 0x412ABA8 Offset: 0x412ABA8 VA: 0x412ABA8
	private void OnDragStart(GameObject gameObject) { }

	// RVA: 0x412AC14 Offset: 0x412AC14 VA: 0x412AC14
	private void OnDragEnd(GameObject gameObject) { }

	[IteratorStateMachine]
	// RVA: 0x412ACB0 Offset: 0x412ACB0 VA: 0x412ACB0
	private IEnumerator ResetWeapon() { }

	// RVA: 0x412A844 Offset: 0x412A844 VA: 0x412A844
	private void AutoModifyPreviewModelAccordingToResolution(ref GameObject go, bool useY = false, float scaley = 0.5, bool isAvatar = false) { }

	// RVA: 0x412B324 Offset: 0x412B324 VA: 0x412B324
	private void AutoShift3DPreview(ref GameObject go, float scalex, float scaley, bool useY) { }

	// RVA: 0x412AD64 Offset: 0x412AD64 VA: 0x412AD64
	private void AutoGen3DPreviewCollider(GameObject go) { }

	// RVA: 0x412B740 Offset: 0x412B740 VA: 0x412B740
	private bool CheckInvaildCollider(Renderer render) { }

	// RVA: 0x412B92C Offset: 0x412B92C VA: 0x412B92C
	public void .ctor() { }

	// RVA: 0x412B9C4 Offset: 0x412B9C4 VA: 0x412B9C4
	private static void .cctor() { }

	[CompilerGenerated]
	// RVA: 0x412BBC4 Offset: 0x412BBC4 VA: 0x412BBC4
	private bool <RefreshTypeScreen>b__48_0(PopMenuData x) { }

	[CompilerGenerated]
	// RVA: 0x412BC54 Offset: 0x412BC54 VA: 0x412BC54
	private int <ResetWeaponPickItems>b__52_0(uint x, uint y) { }

	[CompilerGenerated]
	// RVA: 0x412BC58 Offset: 0x412BC58 VA: 0x412BC58
	private void <GetPopMenuDataList>b__72_0(object obj) { }

	[CompilerGenerated]
	// RVA: 0x412BCDC Offset: 0x412BCDC VA: 0x412BCDC
	private void <GetPopMenuDataList>b__72_1(object obj) { }

	[CompilerGenerated]
	// RVA: 0x412BD60 Offset: 0x412BD60 VA: 0x412BD60
	private int <GetDefaultWeaponIdByType>b__73_0(uint x, uint y) { }

	// RVA: 0x412BD64 Offset: 0x412BD64 VA: 0x412BD64
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x412BD6C Offset: 0x412BD6C VA: 0x412BD6C
	public void <>iFixBaseProxy_OnUIOpen() { }

	// RVA: 0x412BD74 Offset: 0x412BD74 VA: 0x412BD74
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x412BD7C Offset: 0x412BD7C VA: 0x412BD7C
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x412BD84 Offset: 0x412BD84 VA: 0x412BD84
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x412BD8C Offset: 0x412BD8C VA: 0x412BD8C
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x412BD94 Offset: 0x412BD94 VA: 0x412BD94
	public void <>iFixBaseProxy_AfterScreenshot() { }

	// RVA: 0x412BD9C Offset: 0x412BD9C VA: 0x412BD9C
	public void <>iFixBaseProxy_OnHelpButtonClick() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Pin // TypeDefIndex: 23821
{

	// Fields
	public int value__; // 0x0
	public const UIWeaponProficiencyController.Pin Pinned = 1;
	public const UIWeaponProficiencyController.Pin CancelPinned = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum PinView // TypeDefIndex: 23822
{

	// Fields
	public int value__; // 0x0
	public const UIWeaponProficiencyController.PinView Main = 1;
	public const UIWeaponProficiencyController.PinView WeaponList = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ResetWeapon>d__79 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 23823
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIWeaponProficiencyController <>4__this; // 0x20
	private Quaternion <lerproate>5__2; // 0x28
	private float <time>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x412BDA4 Offset: 0x412BDA4 VA: 0x412BDA4
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x412BDD0 Offset: 0x412BDD0 VA: 0x412BDD0 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x412BDD4 Offset: 0x412BDD4 VA: 0x412BDD4 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x412C044 Offset: 0x412C044 VA: 0x412C044 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x412C04C Offset: 0x412C04C VA: 0x412C04C Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x412C08C Offset: 0x412C08C VA: 0x412C08C Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
