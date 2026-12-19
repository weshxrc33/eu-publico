// Dll : Assembly-CSharp.dll
// Namespace: ReactUI
[AddComponentMenu("ReactUI/UI/Bind/Event Bind Button Click")]
public sealed class UIEventBindButtonClick : UIEventBind // TypeDefIndex: 2481
{

	// Fields
	[SerializeField]
	[EventName]
	private string eventName; // 0x68
	private UIButton button; // 0x70
	private SignalDelegateList m_delegateList; // 0x78
	public bool IsInterceptClickEvent; // 0x80
	[CompilerGenerated]
	private Action OnInterceptClickEvent; // 0x88

	// Methods

	// RVA: 0x2318B00 Offset: 0x2318B00 VA: 0x2318B00
	private SignalDelegateList GetDelegateList() { }

	// RVA: 0x2318B58 Offset: 0x2318B58 VA: 0x2318B58 Slot: 10
	protected override void RefreshBind() { }

	// RVA: 0x2318B88 Offset: 0x2318B88 VA: 0x2318B88
	private void Awake() { }

	// RVA: 0x2318D00 Offset: 0x2318D00 VA: 0x2318D00
	private void OnButtonClick() { }

	// RVA: 0x2319034 Offset: 0x2319034 VA: 0x2319034 Slot: 5
	protected override void OnDestroy() { }

	[CompilerGenerated]
	// RVA: 0x231916C Offset: 0x231916C VA: 0x231916C
	public void add_OnInterceptClickEvent(Action value) { }

	[CompilerGenerated]
	// RVA: 0x2319210 Offset: 0x2319210 VA: 0x2319210
	public void remove_OnInterceptClickEvent(Action value) { }

	// RVA: 0x23192B4 Offset: 0x23192B4 VA: 0x23192B4
	public void .ctor() { }
}
