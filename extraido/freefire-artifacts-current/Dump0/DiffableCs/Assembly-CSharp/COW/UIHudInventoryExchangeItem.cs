// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UIHudInventoryExchangeItem : MonoBehaviour // TypeDefIndex: 24419
{

	// Fields
	public UILabel ExchangeNum; // 0x20
	public UISprite ExchangeIcon; // 0x28
	public UILabel ExchangeName; // 0x30
	public UIButton ExchangeBtn; // 0x38
	public UIWidget ExchangeWidget; // 0x40
	public UIWidget ParentWidget; // 0x48
	public GameObject LightMask; // 0x50
	public Transform UIFXContainer; // 0x58
	public Animation UIFXLabelEffect; // 0x60
	public UILabel LabelEffectCount; // 0x68
	public Transform HCQualityContainer; // 0x70
	public UIColor QuailtyBg; // 0x78
	public UISprite LightBG; // 0x80
	public UILabel ValueLabel; // 0x88
	public UILabel WeightLabel; // 0x90
	private LGDPEFPFOBK m_CurrentItem; // 0x98
	private int m_CurrentExchangeCount; // 0xA0
	private BJIJPAFGAEG m_CurrentPickUp; // 0xA8
	private int m_PickCapacity; // 0xB0
	private bool m_IsUselessItem; // 0xB4
	private uint m_AsyncLoadUIAtlasTicket; // 0xB8
	private UITweener[] tweenrs; // 0xC0

	// Methods

	// RVA: 0x4398AB8 Offset: 0x4398AB8 VA: 0x4398AB8
	public void .ctor() { }

	// RVA: 0x4398AC0 Offset: 0x4398AC0 VA: 0x4398AC0
	public void InitUI() { }

	// RVA: 0x4398C60 Offset: 0x4398C60 VA: 0x4398C60
	public void ShowTutorial(bool paramShow) { }

	[IteratorStateMachine]
	// RVA: 0x4398CE0 Offset: 0x4398CE0 VA: 0x4398CE0
	private IEnumerator ShowTutorialLater() { }

	// RVA: 0x4398DB4 Offset: 0x4398DB4 VA: 0x4398DB4
	public void StopTutorial() { }

	// RVA: 0x4398E54 Offset: 0x4398E54 VA: 0x4398E54
	public void SetViewData(LGDPEFPFOBK paramItem, BJIJPAFGAEG pickItem, int pickCapacity, bool isUselessItem) { }

	// RVA: 0x4399420 Offset: 0x4399420 VA: 0x4399420
	public void OnBtnItemActionClick() { }

	// RVA: 0x4399690 Offset: 0x4399690 VA: 0x4399690
	public bool IsSameDataID(uint paramDataID) { }

	// RVA: 0x4399720 Offset: 0x4399720 VA: 0x4399720
	private void ShowLightMask() { }

	// RVA: 0x43999B4 Offset: 0x43999B4 VA: 0x43999B4
	private void HideLightMask() { }

	// RVA: 0x4399A20 Offset: 0x4399A20 VA: 0x4399A20
	public void ShowDropItemEffect(uint count) { }

	// RVA: 0x4399C50 Offset: 0x4399C50 VA: 0x4399C50
	public void Update() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <ShowTutorialLater>d__24 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 24418
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public UIHudInventoryExchangeItem <>4__this; // 0x20

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4398D88 Offset: 0x4398D88 VA: 0x4398D88
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x4399D28 Offset: 0x4399D28 VA: 0x4399D28 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x4399D2C Offset: 0x4399D2C VA: 0x4399D2C Slot: 6
	private bool MoveNext() { }

	[DebuggerHidden]
	// RVA: 0x4399E8C Offset: 0x4399E8C VA: 0x4399E8C Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x4399E94 Offset: 0x4399E94 VA: 0x4399E94 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x4399ED4 Offset: 0x4399ED4 VA: 0x4399ED4 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
