// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIBigEvent_CustomTC_PieceItemController : UIBaseController, IBigEventTemplateIdentifier // TypeDefIndex: 14904
{

	// Fields
	private UIBigEvent_CustomTC_PieceItemView m_View; // 0xB0
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xB8
	private UIModelBigEvent_CustomTC m_UIModelCustomTC; // 0xC0
	private CustomTCPieceInfo m_PieceInfo; // 0xC8
	private ResourceID m_PieceEffectVFXResID; // 0xD0
	private GameObject m_PieceEffectVFXGo; // 0xD8
	private ResourceID m_ProgressVFXResID; // 0xE0
	private GameObject m_ProgressVFXGo; // 0xE8
	private ResourceID m_PieceTransitionVFXResID; // 0xF0
	private GameObject m_PieceTransitionVFXGo; // 0xF8
	private Animation m_ProgressAnimation; // 0x100
	private Animation m_RewardAnimation; // 0x108
	private float m_ProgressTime; // 0x110
	private uint m_OldProgress; // 0x114
	private const string TC_PIECE_IN_ANIM = "UIFX_Jumpsuit23B_TCBigEvent_01";
	private const string TC_PIECE_OUT_ANIM = "UIFX_Jumpsuit23B_TCBigEvent_02";
	private const string TC_PROGRESS_LOOP_ANIM = "UIFX_Jumpsuit23B_TCBoxBtn_Ani_C02_Loop";
	private const string TC_PROGRESS_ONCE_ANIM = "UIFX_Jumpsuit23B_TCBoxBtn_Ani_C02_Once";
	private const string TC_PROGRESS_REWARD_ANIM = "UIFX_Jumpsuit23B_TCBoxBtn_Ani_C02_LoopYellow";
	private const string TC_NORMAL_ANIM = "UIFX_Jumpsuit23B_TCPieceItem_Ani_02";
	private const string TC_REWARD_ANIM = "UIFX_Jumpsuit23B_TCPieceItem_Ani_03";
	private uint m_PlayPieceOutAnimitionDelayCall; // 0x118
	private Coroutine m_ScrollProgressCoroutine; // 0x120
	[CompilerGenerated]
	private EBigEventTemplateUseType <TemplateUseType>k__BackingField; // 0x128

	// Properties
	public CustomTCPieceInfo PieceInfo { get; }
	public EBigEventTemplateUseType TemplateUseType { get; set; }

	// Methods

	// RVA: 0x1799CA4 Offset: 0x1799CA4 VA: 0x1799CA4
	public CustomTCPieceInfo get_PieceInfo() { }

	// RVA: 0x1799CFC Offset: 0x1799CFC VA: 0x1799CFC
	public static ResourceID GetResourceID() { }

	// RVA: 0x1799DA0 Offset: 0x1799DA0 VA: 0x1799DA0 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x179A0BC Offset: 0x179A0BC VA: 0x179A0BC Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x179A458 Offset: 0x179A458 VA: 0x179A458
	public void SetViewData(CustomTCPieceInfo pieceInfo, float width, float height) { }

	// RVA: 0x179A560 Offset: 0x179A560 VA: 0x179A560
	public void RefreshViewInfoBeforeAnimation() { }

	// RVA: 0x179ACF4 Offset: 0x179ACF4 VA: 0x179ACF4
	public void RefreshViewInfo() { }

	// RVA: 0x179A1A4 Offset: 0x179A1A4 VA: 0x179A1A4
	private void DestoryEffectVFX() { }

	// RVA: 0x179B6E0 Offset: 0x179B6E0 VA: 0x179B6E0
	public void PlayPieceAnimitionIn() { }

	// RVA: 0x179B83C Offset: 0x179B83C VA: 0x179B83C
	public void PlayPieceAfterAnimitionIn() { }

	// RVA: 0x179BD7C Offset: 0x179BD7C VA: 0x179BD7C
	public void PlayPieceOutAnimition() { }

	// RVA: 0x179C324 Offset: 0x179C324 VA: 0x179C324
	private void OnClickPieceItemBtn() { }

	// RVA: 0x179C3C4 Offset: 0x179C3C4 VA: 0x179C3C4
	private void ShowPieceItemPreview() { }

	// RVA: 0x179CB9C Offset: 0x179CB9C VA: 0x179CB9C
	private void OnClickProgreseBtn() { }

	// RVA: 0x179BB54 Offset: 0x179BB54 VA: 0x179BB54
	private void InitEffectVFX() { }

	// RVA: 0x179D014 Offset: 0x179D014 VA: 0x179D014
	public void StartProgressAnimation() { }

	[IteratorStateMachine]
	// RVA: 0x179D268 Offset: 0x179D268 VA: 0x179D268
	private IEnumerator ScrollProgress() { }

	// RVA: 0x179B4B0 Offset: 0x179B4B0 VA: 0x179B4B0
	private void RefreshProgressState(CustomTCPieceInfo.TCPieceState state) { }

	// RVA: 0x179D33C Offset: 0x179D33C VA: 0x179D33C Slot: 29
	protected override void OnUIOpenAsChild() { }

	[CompilerGenerated]
	// RVA: 0x179D4C0 Offset: 0x179D4C0 VA: 0x179D4C0 Slot: 56
	public EBigEventTemplateUseType get_TemplateUseType() { }

	[CompilerGenerated]
	// RVA: 0x179D4C8 Offset: 0x179D4C8 VA: 0x179D4C8
	private void set_TemplateUseType(EBigEventTemplateUseType value) { }

	// RVA: 0x179D4D0 Offset: 0x179D4D0 VA: 0x179D4D0 Slot: 59
	public virtual EBigEventTemplateType GetTemplateType() { }

	// RVA: 0x179D46C Offset: 0x179D46C VA: 0x179D46C Slot: 58
	public void OnTemplateUIInit() { }

	// RVA: 0x179D528 Offset: 0x179D528 VA: 0x179D528
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x179D5EC Offset: 0x179D5EC VA: 0x179D5EC
	private void <PlayPieceOutAnimition>b__34_0() { }

	// RVA: 0x179D664 Offset: 0x179D664 VA: 0x179D664
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x179D66C Offset: 0x179D66C VA: 0x179D66C
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x179D674 Offset: 0x179D674 VA: 0x179D674
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14902
{

	// Fields
	public static readonly UIBigEvent_CustomTC_PieceItemController.<>c <>9; // 0x0
	public static Converter<AwardDesc, BaseItemInfo> <>9__36_0; // 0x8

	// Methods

	// RVA: 0x179D67C Offset: 0x179D67C VA: 0x179D67C
	private static void .cctor() { }

	// RVA: 0x179D6E0 Offset: 0x179D6E0 VA: 0x179D6E0
	public void .ctor() { }

	// RVA: 0x179D6E8 Offset: 0x179D6E8 VA: 0x179D6E8
	internal BaseItemInfo <ShowPieceItemPreview>b__36_0(AwardDesc item) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ScrollProgress>d__40 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 14903
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIBigEvent_CustomTC_PieceItemController <>4__this; // 0x20
	private int <FinalCount>5__2; // 0x28
	private float <deltaCount>5__3; // 0x2C
	private float <NowCount>5__4; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x179D310 Offset: 0x179D310 VA: 0x179D310
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x179D770 Offset: 0x179D770 VA: 0x179D770 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x179D774 Offset: 0x179D774 VA: 0x179D774 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x179DAB4 Offset: 0x179DAB4 VA: 0x179DAB4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x179DABC Offset: 0x179DABC VA: 0x179DABC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x179DAFC Offset: 0x179DAFC VA: 0x179DAFC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
