// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UICirclePieChartController : UIBaseController // TypeDefIndex: 20023
{

	// Fields
	private UICirclePieChartView m_View; // 0xB0
	private List<CirclePieChartData> m_PieChartDatas; // 0xB8
	private Dictionary<uint, UISprite> m_SpriteDict; // 0xC0
	private Dictionary<uint, List<UISprite>> m_SpriteChooseDict; // 0xC8
	private Dictionary<uint, List<TweenFill>> m_TweenDict; // 0xD0
	private List<Transform> m_NameplatePosList; // 0xD8
	private GameObject m_EliteVFX; // 0xE0
	private List<UIOccupationNameplateController> m_NameplateCtrlList; // 0xE8
	private const uint MAX_NAMEPLATE_INFO = 3;
	private float m_OutterRadius; // 0xF0
	private float m_InnerRadius; // 0xF4
	private int m_InvertTrd; // 0xF8
	private Vector3 m_CircleAngleOffset; // 0xFC
	public bool IsAnimPlaying; // 0x108
	private uint m_DelayCall; // 0x10C
	private int NormalOffest; // 0x110
	private int VerticalOffset; // 0x114
	private Vector4 NameplateSize; // 0x118
	private Vector4 ExtendNameplateSize; // 0x128
	private Vector4 ExtendNameplateSizeSmall; // 0x138
	private Coroutine m_NameplateCoroutine; // 0x148
	private uint centerId; // 0x150

	// Properties
	public uint CenterID { get; }

	// Methods

	// RVA: 0x2EB76E8 Offset: 0x2EB76E8 VA: 0x2EB76E8
	public uint get_CenterID() { }

	// RVA: 0x2EB7748 Offset: 0x2EB7748 VA: 0x2EB7748
	public static ResourceID GetResourceID() { }

	// RVA: 0x2EB77F4 Offset: 0x2EB77F4 VA: 0x2EB77F4 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2EB9C1C Offset: 0x2EB9C1C VA: 0x2EB9C1C Slot: 38
	protected override void OnDestroy() { }

	// RVA: 0x2EB9CE8 Offset: 0x2EB9CE8 VA: 0x2EB9CE8
	public void SetEmptyStates(uint gamesNum, uint targetNum, uint matchMode = 0) { }

	// RVA: 0x2EBA1B0 Offset: 0x2EBA1B0 VA: 0x2EBA1B0
	public void SetViewData(List<CirclePieChartData> pieChartDatas) { }

	// RVA: 0x2EBB524 Offset: 0x2EBB524 VA: 0x2EBB524
	private void PlayAnim() { }

	[IteratorStateMachine]
	// RVA: 0x2EBBBF8 Offset: 0x2EBBBF8 VA: 0x2EBBBF8
	private IEnumerator ShowNameplateAnimInOrder() { }

	// RVA: 0x2EBBF44 Offset: 0x2EBBF44 VA: 0x2EBBF44
	public void PlayCirclesTween() { }

	// RVA: 0x2EBB300 Offset: 0x2EBB300 VA: 0x2EBB300
	private void UpdateNameplateTrans(Transform nameplateTran, Vector3 targetAngle, out Vector3 targetPos, bool isSmallBG) { }

	// RVA: 0x2EBB788 Offset: 0x2EBB788 VA: 0x2EBB788
	private void UpdateNameplatePosConfilct() { }

	// RVA: 0x2EBC5F0 Offset: 0x2EBC5F0 VA: 0x2EBC5F0
	private Rect GetExpendPosRect(Vector3 position, bool isExtendBig) { }

	// RVA: 0x2EBBCA8 Offset: 0x2EBBCA8 VA: 0x2EBBCA8
	private void SetCircleCenter(CirclePieChartData data) { }

	// RVA: 0x2EBC6C0 Offset: 0x2EBC6C0 VA: 0x2EBC6C0
	public void OnNameplateClicked(uint clickedId, bool isExtend) { }

	// RVA: 0x2EBD0FC Offset: 0x2EBD0FC VA: 0x2EBD0FC
	private void OnHelpBtnClick() { }

	// RVA: 0x2EBD2CC Offset: 0x2EBD2CC VA: 0x2EBD2CC
	private void OnCircleBtnCliked() { }

	// RVA: 0x2EBD7B0 Offset: 0x2EBD7B0 VA: 0x2EBD7B0 Slot: 46
	public override void BeforeScreenshot() { }

	// RVA: 0x2EBDF88 Offset: 0x2EBDF88 VA: 0x2EBDF88 Slot: 47
	public override void AfterScreenshot() { }

	// RVA: 0x2EBE1E4 Offset: 0x2EBE1E4 VA: 0x2EBE1E4
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x2EBE3CC Offset: 0x2EBE3CC VA: 0x2EBE3CC
	private void <PlayAnim>b__29_0() { }

	// RVA: 0x2EBE3D8 Offset: 0x2EBE3D8 VA: 0x2EBE3D8
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2EBE3E0 Offset: 0x2EBE3E0 VA: 0x2EBE3E0
	public void <>iFixBaseProxy_OnDestroy() { }

	// RVA: 0x2EBE3E8 Offset: 0x2EBE3E8 VA: 0x2EBE3E8
	public void <>iFixBaseProxy_BeforeScreenshot() { }

	// RVA: 0x2EBE3F0 Offset: 0x2EBE3F0 VA: 0x2EBE3F0
	public void <>iFixBaseProxy_AfterScreenshot() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 20020
{

	// Fields
	public static readonly UICirclePieChartController.<>c <>9; // 0x0
	public static Comparison<CirclePieChartData> <>9__28_0; // 0x8
	public static Func<CirclePieChartData, float> <>9__28_1; // 0x10
	public static Func<CirclePieChartData, float> <>9__31_0; // 0x18
	public static Func<CirclePieChartData, float> <>9__36_1; // 0x20

	// Methods

	// RVA: 0x2EBE3F8 Offset: 0x2EBE3F8 VA: 0x2EBE3F8
	private static void .cctor() { }

	// RVA: 0x2EBE45C Offset: 0x2EBE45C VA: 0x2EBE45C
	public void .ctor() { }

	// RVA: 0x2EBE464 Offset: 0x2EBE464 VA: 0x2EBE464
	internal int <SetViewData>b__28_0(CirclePieChartData x, CirclePieChartData y) { }

	// RVA: 0x2EBE494 Offset: 0x2EBE494 VA: 0x2EBE494
	internal float <SetViewData>b__28_1(CirclePieChartData x) { }

	// RVA: 0x2EBE4AC Offset: 0x2EBE4AC VA: 0x2EBE4AC
	internal float <PlayCirclesTween>b__31_0(CirclePieChartData x) { }

	// RVA: 0x2EBE4C4 Offset: 0x2EBE4C4 VA: 0x2EBE4C4
	internal float <OnNameplateClicked>b__36_1(CirclePieChartData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass36_0 // TypeDefIndex: 20021
{

	// Fields
	public uint clickedId; // 0x10
	public Predicate<CirclePieChartData> <>9__0; // 0x18

	// Methods

	// RVA: 0x2EBD0B4 Offset: 0x2EBD0B4 VA: 0x2EBD0B4
	public void .ctor() { }

	// RVA: 0x2EBE4DC Offset: 0x2EBE4DC VA: 0x2EBE4DC
	internal bool <OnNameplateClicked>b__0(CirclePieChartData x) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowNameplateAnimInOrder>d__30 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 20022
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UICirclePieChartController <>4__this; // 0x20
	private uint <frameCount>5__2; // 0x28
	private List.Enumerator<UIOccupationNameplateController> <>7__wrap2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x2EBC584 Offset: 0x2EBC584 VA: 0x2EBC584
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x2EBE500 Offset: 0x2EBE500 VA: 0x2EBE500 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x2EBE578 Offset: 0x2EBE578 VA: 0x2EBE578 Slot: 6
	private bool MoveNext() { }

	// RVA: 0x2EBE824 Offset: 0x2EBE824 VA: 0x2EBE824
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x2EBE8B4 Offset: 0x2EBE8B4 VA: 0x2EBE8B4 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x2EBE8BC Offset: 0x2EBE8BC VA: 0x2EBE8BC Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x2EBE8FC Offset: 0x2EBE8FC VA: 0x2EBE8FC Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
