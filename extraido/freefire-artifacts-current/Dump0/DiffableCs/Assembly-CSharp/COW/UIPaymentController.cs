// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentController : UINavigationController, IUIModelDataChangeObserver // TypeDefIndex: 22921
{

	// Fields
	private static readonly int[] TAB_ORDER_SHOP_BUILD_SHOP_FIRST; // 0x0
	private static readonly int[] TAB_ORDER_SHOP_BUILD; // 0x8
	private static readonly Dictionary<int, UIPaymentController.TabInfo> TAB_INFO; // 0x10
	private Dictionary<int, UIPaymentController.PaymentTabContentController> m_Tabs; // 0x128
	private UIPaymentController.Tab m_CurrentTab; // 0x130
	private int m_CurrentSubTab; // 0x134
	private UIPaymentView m_View; // 0x138
	private UIModelActivity m_ModelActivity; // 0x140
	private UIModelPayment m_ModelPayment; // 0x148
	private UIModelEvoPass m_ModelEvoPass; // 0x150
	private UIModelNewPlayerIAPBundle m_ModelNewPlayerIAPBundle; // 0x158
	private UIModelPrime m_ModelPrime; // 0x160
	private UIModelSquadTreasure m_ModelSquadTreasure; // 0x168
	private UIPaymentController.Tab m_Tab; // 0x170
	private UIPaymentController.PaymentGotoParams m_PaymentGotoParams; // 0x178
	private uint m_LupUnlockId; // 0x180
	private bool m_HasTabCreated; // 0x184
	private float m_EnterTime; // 0x188
	private bool m_LoggedWaitNetTime; // 0x18C
	private UIPrimePrivilegeBadgeController m_BadgeCtrl; // 0x190
	private UIPaymentController.Tab m_ReturnTab; // 0x198
	private bool m_AutoPopupInviteWnd; // 0x19C
	private GameObject m_PrimeLevelUpVFXObj; // 0x1A0
	private GameObject m_PrimePointsLightVFXObj; // 0x1A8
	private readonly Dictionary<int, UIPaymentTabItemController> m_TabItems; // 0x1B0
	private const string SQUAD_TREASURE_GOTO_KEY = "SQUAD_TREASURE_GOTO_KEY_{0}_{1}";
	private float m_PrimeLabelAnimationDuration; // 0x1B8
	private Coroutine m_PrimeLabelAnimationCoroutine; // 0x1C0
	private const float SCROLL_VIEW_LOCAL_POSITION_Y = -102;
	private const float PANEL_BASE_CLIP_REGION_W = 500;
	private const float LEFT_CONTAINER_LOCAL_POSITION_Y = 262;
	private const float LEFT_TAB_LOCAL_POSITION_Y = 6;

	// Properties
	private static int[] TabOrder { get; }
	public static UIPaymentController.Tab DefaultTab { get; }
	public static UIPaymentController.Tab DefaultChargeTab { get; }
	public static bool CanHandleDebt { get; }

	// Methods

	// RVA: 0x3D20EAC Offset: 0x3D20EAC VA: 0x3D20EAC
	private static int[] get_TabOrder() { }

	// RVA: 0x3D20FE0 Offset: 0x3D20FE0 VA: 0x3D20FE0
	public static UIPaymentController.Tab get_DefaultTab() { }

	// RVA: 0x3D2128C Offset: 0x3D2128C VA: 0x3D2128C
	public static UIPaymentController.Tab get_DefaultChargeTab() { }

	// RVA: 0x3D21420 Offset: 0x3D21420 VA: 0x3D21420
	public static bool get_CanHandleDebt() { }

	// RVA: 0x3D214C0 Offset: 0x3D214C0 VA: 0x3D214C0
	public static bool TryGetTabInfo(UIPaymentController.Tab tab, out UIPaymentController.TabInfo tabInfo) { }

	// RVA: 0x3D21598 Offset: 0x3D21598 VA: 0x3D21598
	public static bool IsTabVisible(UIPaymentController.Tab tab) { }

	// RVA: 0x3D216A0 Offset: 0x3D216A0 VA: 0x3D216A0
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D2174C Offset: 0x3D2174C VA: 0x3D2174C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D21DD4 Offset: 0x3D21DD4 VA: 0x3D21DD4
	private void InitTabAndCheckGetPayLevelInfo() { }

	// RVA: 0x3D22620 Offset: 0x3D22620 VA: 0x3D22620
	public void RefreshAll(bool notGoToDefault = false) { }

	// RVA: 0x3D2216C Offset: 0x3D2216C VA: 0x3D2216C
	private void CreateTabUI(bool repositon = true) { }

	// RVA: 0x3D23204 Offset: 0x3D23204 VA: 0x3D23204
	private void LogLobbyPerformanceWaitNetTime() { }

	// RVA: 0x3D22574 Offset: 0x3D22574 VA: 0x3D22574
	private void GotoByNavigation() { }

	// RVA: 0x3D232D4 Offset: 0x3D232D4 VA: 0x3D232D4 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D2382C Offset: 0x3D2382C VA: 0x3D2382C
	private void OnTabItemGotoTab(UiPaymentGotoTabContext parameters) { }

	// RVA: 0x3D23CB8 Offset: 0x3D23CB8 VA: 0x3D23CB8
	private void OnTabItemGotoTabInternal(UiPaymentGotoTabInternalContext parameters) { }

	// RVA: 0x3D2409C Offset: 0x3D2409C VA: 0x3D2409C
	private void RefreshBG() { }

	// RVA: 0x3D241C0 Offset: 0x3D241C0 VA: 0x3D241C0 Slot: 58
	public override void OnNavigationClosed() { }

	// RVA: 0x3D245EC Offset: 0x3D245EC VA: 0x3D245EC Slot: 57
	public override void OnNavigationShowed(UINavigationData navigationData, bool isRoot = false) { }

	// RVA: 0x3D254F8 Offset: 0x3D254F8 VA: 0x3D254F8 Slot: 36
	protected override void OnVisibilityChanged() { }

	// RVA: 0x3D2291C Offset: 0x3D2291C VA: 0x3D2291C
	private void Goto(UIPaymentController.Tab tab, UIPaymentController.PaymentGotoParams paymentGotoParams, uint lupUnlockId = 0, bool autoPopupInviteWnd = false) { }

	// RVA: 0x3D25A30 Offset: 0x3D25A30 VA: 0x3D25A30
	private void PlayGrowthFundV2UnlockVFX(UIPaymentController.Tab tab, uint lupUnlockId) { }

	// RVA: 0x3D255B0 Offset: 0x3D255B0 VA: 0x3D255B0
	private void CheckAutoPopupInviteWnd(UIPaymentController.Tab tab, bool autoPopupInviteWnd) { }

	// RVA: 0x3D256A8 Offset: 0x3D256A8 VA: 0x3D256A8
	private UIPaymentController.PaymentTabContentController Open(UIPaymentController.Tab tab) { }

	// RVA: 0x3D2309C Offset: 0x3D2309C VA: 0x3D2309C
	private void RefreshCurrentTabContent() { }

	// RVA: 0x3D25BF4 Offset: 0x3D25BF4 VA: 0x3D25BF4 Slot: 78
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D25D44 Offset: 0x3D25D44 VA: 0x3D25D44 Slot: 77
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D23BC0 Offset: 0x3D23BC0 VA: 0x3D23BC0
	public void RefreshTableAndScrollView(bool needScroll, float dragAmoung = 1) { }

	// RVA: 0x3D25F84 Offset: 0x3D25F84 VA: 0x3D25F84 Slot: 60
	protected override void OnPopupWindowListChange() { }

	// RVA: 0x3D24DB4 Offset: 0x3D24DB4 VA: 0x3D24DB4
	private void TryGotoSquadTreasure() { }

	// RVA: 0x3D26088 Offset: 0x3D26088 VA: 0x3D26088 Slot: 74
	public override bool OverwriteBackButtonLogic() { }

	// RVA: 0x3D24F7C Offset: 0x3D24F7C VA: 0x3D24F7C
	private void RefreshPrimeEntrance() { }

	// RVA: 0x3D26118 Offset: 0x3D26118 VA: 0x3D26118
	private void RefreshPrimePointsLabelStyle(bool isMax) { }

	[IteratorStateMachine]
	// RVA: 0x3D26298 Offset: 0x3D26298 VA: 0x3D26298
	private IEnumerator RefreshPrimeEntranceLabelCoroutine(int primeLabelAnimationStartValue, int primeLabelAnimationTargetValue) { }

	// RVA: 0x3D26394 Offset: 0x3D26394 VA: 0x3D26394
	private float EaseInCubic(float x) { }

	// RVA: 0x3D24320 Offset: 0x3D24320 VA: 0x3D24320
	private void RefreshPrimeEntranceLabelDirectly() { }

	// RVA: 0x3D24574 Offset: 0x3D24574 VA: 0x3D24574
	private void ResetPrimeChangeFlag() { }

	[IteratorStateMachine]
	// RVA: 0x3D2640C Offset: 0x3D2640C VA: 0x3D2640C
	private IEnumerator InitPrimeEntranceCoroutine() { }

	// RVA: 0x3D220FC Offset: 0x3D220FC VA: 0x3D220FC
	private void InitPrimeEntrance() { }

	// RVA: 0x3D264E8 Offset: 0x3D264E8 VA: 0x3D264E8
	private void OnPrimeBtnClick() { }

	// RVA: 0x3D2664C Offset: 0x3D2664C VA: 0x3D2664C
	public void .ctor() { }

	// RVA: 0x3D26774 Offset: 0x3D26774 VA: 0x3D26774
	private static void .cctor() { }

	// RVA: 0x3D2713C Offset: 0x3D2713C VA: 0x3D2713C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D27144 Offset: 0x3D27144 VA: 0x3D27144
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3D2714C Offset: 0x3D2714C VA: 0x3D2714C
	public void <>iFixBaseProxy_OnNavigationClosed() { }

	// RVA: 0x3D27154 Offset: 0x3D27154 VA: 0x3D27154
	public void <>iFixBaseProxy_OnNavigationShowed(UINavigationData P0, bool P1) { }

	// RVA: 0x3D2715C Offset: 0x3D2715C VA: 0x3D2715C
	public void <>iFixBaseProxy_OnVisibilityChanged() { }

	// RVA: 0x3D27164 Offset: 0x3D27164 VA: 0x3D27164
	public void <>iFixBaseProxy_OnPopupWindowListChange() { }

	// RVA: 0x3D2716C Offset: 0x3D2716C VA: 0x3D2716C
	public bool <>iFixBaseProxy_OverwriteBackButtonLogic() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Tab // TypeDefIndex: 22909
{

	// Fields
	public int value__; // 0x0
	public const UIPaymentController.Tab None = 0;
	public const UIPaymentController.Tab IAP = 1;
	public const UIPaymentController.Tab RebateCard = 2;
	public const UIPaymentController.Tab Bundle = 3;
	public const UIPaymentController.Tab FirstTime = 4;
	public const UIPaymentController.Tab Total = 5;
	public const UIPaymentController.Tab Activity = 6;
	public const UIPaymentController.Tab Shop = 7;
	public const UIPaymentController.Tab DiamondEvent = 8;
	public const UIPaymentController.Tab Subscription = 9;
	public const UIPaymentController.Tab GrowthFund = 10;
	public const UIPaymentController.Tab TopUpEvent = 11;
	public const UIPaymentController.Tab MemberShip = 12;
	public const UIPaymentController.Tab EvoGunMembership = 13;
	public const UIPaymentController.Tab NewBie = 14;
	public const UIPaymentController.Tab GrowthFundV2 = 15;
	public const UIPaymentController.Tab SquadTreasure = 16;
	public const UIPaymentController.Tab UpperLimit = 17;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EBundleType // TypeDefIndex: 22910
{

	// Fields
	public int value__; // 0x0
	public const UIPaymentController.EBundleType Default = 0;
	public const UIPaymentController.EBundleType Bundle = 1;
	public const UIPaymentController.EBundleType Newbie = 2;
	public const UIPaymentController.EBundleType UpperLimit = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class TabInfo // TypeDefIndex: 22911
{

	// Fields
	public string NameLocKey; // 0x10
	public ETipsType TipsType; // 0x18
	public Func<bool> Visible; // 0x20
	public string NoteLocKey; // 0x28
	public bool LogClick; // 0x30
	public bool SubTab; // 0x31

	// Methods

	// RVA: 0x3D27134 Offset: 0x3D27134 VA: 0x3D27134
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class PaymentGotoParams // TypeDefIndex: 22912
{

	// Fields
	public int SubTabIndex; // 0x10

	// Methods

	// RVA: 0x3D23BB0 Offset: 0x3D23BB0 VA: 0x3D23BB0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[AddComponentMenu("")]
public class PaymentTabContentController : UIBaseController // TypeDefIndex: 22913
{

	// Methods

	// RVA: 0x3D27174 Offset: 0x3D27174 VA: 0x3D27174 Slot: 56
	public virtual void GotoByParams(UIPaymentController.PaymentGotoParams parameters) { }

	// RVA: 0x3D271D8 Offset: 0x3D271D8 VA: 0x3D271D8 Slot: 57
	public virtual void RefreshContent() { }

	// RVA: 0x3D27234 Offset: 0x3D27234 VA: 0x3D27234 Slot: 58
	public virtual void OnPopUpWindowListChange(bool isCovered) { }

	// RVA: 0x3D27298 Offset: 0x3D27298 VA: 0x3D27298
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class ImageIterator // TypeDefIndex: 22916
{

	// Fields
	private static UIPaymentController.ImageIterator _I; // 0x0
	public Dictionary<int, int> PoolState; // 0x10
	public Dictionary<int, List<string>> IndexPool; // 0x18

	// Properties
	public static UIPaymentController.ImageIterator I { get; }

	// Methods

	// RVA: 0x3D27320 Offset: 0x3D27320 VA: 0x3D27320
	private void .ctor() { }

	// RVA: 0x3D27400 Offset: 0x3D27400 VA: 0x3D27400
	public static UIPaymentController.ImageIterator get_I() { }

	// RVA: 0x3D27684 Offset: 0x3D27684 VA: 0x3D27684
	public string Next(UIPaymentController.ImageIterator.ImageType type) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ImageType // TypeDefIndex: 22914
{

	// Fields
	public int value__; // 0x0
	public const UIPaymentController.ImageIterator.ImageType MainImage = 0;
	public const UIPaymentController.ImageIterator.ImageType SubImage = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22915
{

	// Fields
	public static readonly UIPaymentController.ImageIterator.<>c <>9; // 0x0
	public static Converter<CSVBaseData, string> <>9__4_0; // 0x8

	// Methods

	// RVA: 0x3D278F4 Offset: 0x3D278F4 VA: 0x3D278F4
	private static void .cctor() { }

	// RVA: 0x3D27958 Offset: 0x3D27958 VA: 0x3D27958
	public void .ctor() { }

	// RVA: 0x3D27960 Offset: 0x3D27960 VA: 0x3D27960
	internal string <get_I>b__4_0(CSVBaseData csvBaseData) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22917
{

	// Fields
	public static readonly UIPaymentController.<>c <>9; // 0x0
	public static Func<int, bool> <>9__8_0; // 0x8

	// Methods

	// RVA: 0x3D279E8 Offset: 0x3D279E8 VA: 0x3D279E8
	private static void .cctor() { }

	// RVA: 0x3D27A4C Offset: 0x3D27A4C VA: 0x3D27A4C
	public void .ctor() { }

	// RVA: 0x3D27A54 Offset: 0x3D27A54 VA: 0x3D27A54
	internal bool <get_DefaultTab>b__8_0(int t) { }

	// RVA: 0x3D27A70 Offset: 0x3D27A70 VA: 0x3D27A70
	internal bool <.cctor>b__83_0() { }

	// RVA: 0x3D27A78 Offset: 0x3D27A78 VA: 0x3D27A78
	internal bool <.cctor>b__83_1() { }

	// RVA: 0x3D27AEC Offset: 0x3D27AEC VA: 0x3D27AEC
	internal bool <.cctor>b__83_2() { }

	// RVA: 0x3D27BB8 Offset: 0x3D27BB8 VA: 0x3D27BB8
	internal bool <.cctor>b__83_3() { }

	// RVA: 0x3D27C84 Offset: 0x3D27C84 VA: 0x3D27C84
	internal bool <.cctor>b__83_4() { }

	// RVA: 0x3D27CF8 Offset: 0x3D27CF8 VA: 0x3D27CF8
	internal bool <.cctor>b__83_5() { }

	// RVA: 0x3D27DFC Offset: 0x3D27DFC VA: 0x3D27DFC
	internal bool <.cctor>b__83_6() { }

	// RVA: 0x3D27EE0 Offset: 0x3D27EE0 VA: 0x3D27EE0
	internal bool <.cctor>b__83_7() { }

	// RVA: 0x3D27FAC Offset: 0x3D27FAC VA: 0x3D27FAC
	internal bool <.cctor>b__83_8() { }

	// RVA: 0x3D28078 Offset: 0x3D28078 VA: 0x3D28078
	internal bool <.cctor>b__83_9() { }

	// RVA: 0x3D28154 Offset: 0x3D28154 VA: 0x3D28154
	internal bool <.cctor>b__83_10() { }

	// RVA: 0x3D2826C Offset: 0x3D2826C VA: 0x3D2826C
	internal bool <.cctor>b__83_11() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass50_0 // TypeDefIndex: 22918
{

	// Fields
	public uint groupId; // 0x10

	// Methods

	// RVA: 0x3D24DAC Offset: 0x3D24DAC VA: 0x3D24DAC
	public void .ctor() { }

	// RVA: 0x3D282E0 Offset: 0x3D282E0 VA: 0x3D282E0
	internal bool <OnNavigationShowed>b__0(ActivityGroupDesc x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <InitPrimeEntranceCoroutine>d__79 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22919
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPaymentController <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D264BC Offset: 0x3D264BC VA: 0x3D264BC
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D28304 Offset: 0x3D28304 VA: 0x3D28304 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D28308 Offset: 0x3D28308 VA: 0x3D28308 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D2870C Offset: 0x3D2870C VA: 0x3D2870C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D28714 Offset: 0x3D28714 VA: 0x3D28714 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D28754 Offset: 0x3D28754 VA: 0x3D28754 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <RefreshPrimeEntranceLabelCoroutine>d__71 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22920
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPaymentController <>4__this; // 0x20
	public int primeLabelAnimationStartValue; // 0x28
	public int primeLabelAnimationTargetValue; // 0x2C
	private int <levelNeedPoint>5__2; // 0x30
	private float <elapsedTime>5__3; // 0x34

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D26368 Offset: 0x3D26368 VA: 0x3D26368
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D2875C Offset: 0x3D2875C VA: 0x3D2875C Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D28760 Offset: 0x3D28760 VA: 0x3D28760 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D28D5C Offset: 0x3D28D5C VA: 0x3D28D5C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D28D64 Offset: 0x3D28D64 VA: 0x3D28D64 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D28DA4 Offset: 0x3D28DA4 VA: 0x3D28DA4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
