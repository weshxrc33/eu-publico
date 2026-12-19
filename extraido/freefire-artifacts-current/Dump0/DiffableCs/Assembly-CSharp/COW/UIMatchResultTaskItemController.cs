// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIMatchResultTaskItemController : UIEasyListItemController, UITable2.IUITable2Item // TypeDefIndex: 22741
{

	// Fields
	private UIMatchResultTaskItemView m_View; // 0xC8
	private uint m_CurrentValue; // 0xD0
	private uint m_BeforeValue; // 0xD4
	private uint m_TargetValue; // 0xD8
	private Coroutine m_PlayAnimCoroutine; // 0xE0
	private bool m_PlayAnim; // 0xE8
	private MatchResultTaskInfo m_InfoData; // 0xF0
	private UIStandardItemMiniController m_AwardCtrl1; // 0xF8
	private UIStandardItemMiniController m_AwardCtrl2; // 0x100
	private List<UIStandardItemMiniController> m_StandardItemMiniControllers; // 0x108
	private bool OnDisableAlreadyHandleFlag; // 0x110
	private const string TaskProgressStringFormat = "[ffffff]{0}[ababab]/{1}";
	private readonly string[] m_TaskTypeIcon; // 0x118

	// Methods

	// RVA: 0x3C3B710 Offset: 0x3C3B710 VA: 0x3C3B710
	public static ResourceID GetResourceID() { }

	// RVA: 0x3C3B7BC Offset: 0x3C3B7BC VA: 0x3C3B7BC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3C3BA50 Offset: 0x3C3BA50 VA: 0x3C3BA50 Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3C3BAD4 Offset: 0x3C3BAD4 VA: 0x3C3BAD4
	private void OnSpecialBtnClick() { }

	// RVA: 0x3C3BD0C Offset: 0x3C3BD0C VA: 0x3C3BD0C Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x3C3DFCC Offset: 0x3C3DFCC VA: 0x3C3DFCC
	private void SetSlayDragonTaskView(MatchResultTaskType type) { }

	// RVA: 0x3C3CA80 Offset: 0x3C3CA80 VA: 0x3C3CA80
	private void SetDataCommon(MatchResultTaskInfo infoData) { }

	// RVA: 0x3C3D9D0 Offset: 0x3C3D9D0 VA: 0x3C3D9D0
	private void SetTemplateTaskView(MatchResultTaskInfo infoData) { }

	// RVA: 0x3C3CFA8 Offset: 0x3C3CFA8 VA: 0x3C3CFA8
	private void SetChallengeData(MatchResultTaskInfo infoData) { }

	[IteratorStateMachine]
	// RVA: 0x3C3E5B4 Offset: 0x3C3E5B4 VA: 0x3C3E5B4
	private IEnumerator PlayAnim(bool isShowGainedAni) { }

	// RVA: 0x3C3E680 Offset: 0x3C3E680 VA: 0x3C3E680
	private void OnDisable() { }

	// RVA: 0x3C3E8D8 Offset: 0x3C3E8D8 VA: 0x3C3E8D8 Slot: 64
	public object SetTable2ItemData(int index, object data, object viewState) { }

	// RVA: 0x3C3E980 Offset: 0x3C3E980 VA: 0x3C3E980 Slot: 65
	public void SetPosition(Vector2 position) { }

	// RVA: 0x3C3EA18 Offset: 0x3C3EA18 VA: 0x3C3EA18 Slot: 66
	public void SetTable2Visible(bool visible) { }

	// RVA: 0x3C3EA94 Offset: 0x3C3EA94 VA: 0x3C3EA94
	public void .ctor() { }

	// RVA: 0x3C3EC38 Offset: 0x3C3EC38 VA: 0x3C3EC38
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3C3EC40 Offset: 0x3C3EC40 VA: 0x3C3EC40
	public void <>iFixBaseProxy_OnUIDestory() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22739
{

	// Fields
	public static readonly UIMatchResultTaskItemController.<>c <>9; // 0x0
	public static Converter<BundleShowData, BaseItemInfo> <>9__17_0; // 0x8

	// Methods

	// RVA: 0x3C3EC48 Offset: 0x3C3EC48 VA: 0x3C3EC48
	private static void .cctor() { }

	// RVA: 0x3C3ECAC Offset: 0x3C3ECAC VA: 0x3C3ECAC
	public void .ctor() { }

	// RVA: 0x3C3ECB4 Offset: 0x3C3ECB4 VA: 0x3C3ECB4
	internal BaseItemInfo <SetViewData>b__17_0(BundleShowData temp) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <PlayAnim>d__22 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22740
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIMatchResultTaskItemController <>4__this; // 0x20
	public bool isShowGainedAni; // 0x28
	private float <lerpValue>5__2; // 0x2C

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3C3ED3C Offset: 0x3C3ED3C VA: 0x3C3ED3C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3C3ED68 Offset: 0x3C3ED68 VA: 0x3C3ED68 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3C3ED6C Offset: 0x3C3ED6C VA: 0x3C3ED6C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3C3F13C Offset: 0x3C3F13C VA: 0x3C3F13C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3C3F144 Offset: 0x3C3F144 VA: 0x3C3F144 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3C3F184 Offset: 0x3C3F184 VA: 0x3C3F184 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
