// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIPaymentDiamondEventController : UIPaymentController.PaymentTabContentController, IUIModelDataChangeObserver // TypeDefIndex: 22926
{

	// Fields
	private UIPaymentDiamondEventView m_View; // 0xB0
	private UIModelPayment m_model; // 0xB8
	private List<UIPaymentDiamondItemController> m_Items; // 0xC0
	private string m_ItemIdentifier; // 0xC8
	private bool m_Purchased; // 0xD0
	private int[] m_DiscountFontSize; // 0xD8
	private int[] m_OffFontSize; // 0xE0
	private Color[] m_OutLineColor; // 0xE8
	private Color[] m_BackgroundColor; // 0xF0
	private Color[] m_BackLineColor; // 0xF8
	private Color[] m_PointColor; // 0x100
	private Color[] m_BackgroundTriangleColor; // 0x108
	private Vector2[] m_BackgroundTriangleSize; // 0x110
	private int[] m_BackgroundTrianglePositionY; // 0x118
	private string[] m_EffectID; // 0x120
	private string[] m_SoundID; // 0x128
	private int m_DefaultLabelSize; // 0x130
	private Color m_DefaultColor; // 0x134
	private Vector2 m_DefaultSize; // 0x144
	private int m_DefaultPositionY; // 0x14C
	private Action m_ClickGoPos; // 0x150
	private float m_Progress; // 0x158
	private uint m_DiamondCount; // 0x15C
	private int m_CurrentIndex; // 0x160
	private bool m_IsNeedRefresh; // 0x164
	private const int LSMCOUNT = 4;
	private const int ITEMWIDTH = 260;
	private List<UILabel> m_CountLabels; // 0x168
	private IEnumerator m_ProgressCoroutine; // 0x170

	// Methods

	// RVA: 0x3D28DB4 Offset: 0x3D28DB4 VA: 0x3D28DB4
	public static ResourceID GetResourceID() { }

	// RVA: 0x3D28E60 Offset: 0x3D28E60 VA: 0x3D28E60 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x3D2970C Offset: 0x3D2970C VA: 0x3D2970C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x3D297A8 Offset: 0x3D297A8 VA: 0x3D297A8 Slot: 59
	public void OnDataChanged(UIBaseModel model, uint propID, object[] param) { }

	// RVA: 0x3D2A0B4 Offset: 0x3D2A0B4 VA: 0x3D2A0B4 Slot: 60
	public uint GetInterestedPropID(UIBaseModel model) { }

	// RVA: 0x3D2A140 Offset: 0x3D2A140 VA: 0x3D2A140 Slot: 57
	public override void RefreshContent() { }

	// RVA: 0x3D2A5E8 Offset: 0x3D2A5E8 VA: 0x3D2A5E8
	private void RefreshDiamondItemList(int diamondCount) { }

	[IteratorStateMachine]
	// RVA: 0x3D2A520 Offset: 0x3D2A520 VA: 0x3D2A520
	private IEnumerator StartRunProgress(float progress) { }

	// RVA: 0x3D29930 Offset: 0x3D29930 VA: 0x3D29930
	private void RefreshContentWithoutAnim() { }

	// RVA: 0x3D29E74 Offset: 0x3D29E74 VA: 0x3D29E74
	private void OnPurchased(string productIdentifier) { }

	// RVA: 0x3D2B860 Offset: 0x3D2B860 VA: 0x3D2B860
	private void RefreshCountDownTime() { }

	// RVA: 0x3D2BA38 Offset: 0x3D2BA38 VA: 0x3D2BA38
	private void OnClickGoPos() { }

	// RVA: 0x3D2BAB4 Offset: 0x3D2BAB4 VA: 0x3D2BAB4
	public void .ctor() { }

	// RVA: 0x3D2C2C0 Offset: 0x3D2C2C0 VA: 0x3D2C2C0
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x3D2C2C8 Offset: 0x3D2C2C8 VA: 0x3D2C2C8
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x3D2C2D0 Offset: 0x3D2C2D0 VA: 0x3D2C2D0
	public void <>iFixBaseProxy_RefreshContent() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 22923
{

	// Fields
	public static readonly UIPaymentDiamondEventController.<>c <>9; // 0x0
	public static OnFinished <>9__39_0; // 0x8

	// Methods

	// RVA: 0x3D2C32C Offset: 0x3D2C32C VA: 0x3D2C32C
	private static void .cctor() { }

	// RVA: 0x3D2C390 Offset: 0x3D2C390 VA: 0x3D2C390
	public void .ctor() { }

	// RVA: 0x3D2C398 Offset: 0x3D2C398 VA: 0x3D2C398
	internal void <RefreshCountDownTime>b__39_0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass37_0 // TypeDefIndex: 22924
{

	// Fields
	public uint goPosType; // 0x10
	public uint goPos; // 0x14
	public string subPos; // 0x18

	// Methods

	// RVA: 0x3D2BA30 Offset: 0x3D2BA30 VA: 0x3D2BA30
	public void .ctor() { }

	// RVA: 0x3D2C39C Offset: 0x3D2C39C VA: 0x3D2C39C
	internal void <RefreshContentWithoutAnim>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <StartRunProgress>d__36 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 22925
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIPaymentDiamondEventController <>4__this; // 0x20
	public float progress; // 0x28
	private float[] <parts>5__2; // 0x30
	private int <currentIndex>5__3; // 0x38

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x3D2B834 Offset: 0x3D2B834 VA: 0x3D2B834
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x3D2C484 Offset: 0x3D2C484 VA: 0x3D2C484 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x3D2C488 Offset: 0x3D2C488 VA: 0x3D2C488 Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x3D2C8F8 Offset: 0x3D2C8F8 VA: 0x3D2C8F8 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x3D2C900 Offset: 0x3D2C900 VA: 0x3D2C900 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x3D2C940 Offset: 0x3D2C940 VA: 0x3D2C940 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
