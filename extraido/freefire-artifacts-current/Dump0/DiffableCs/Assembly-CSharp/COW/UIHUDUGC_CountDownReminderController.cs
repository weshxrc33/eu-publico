// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_CountDownReminderController : UIHUDUGC_InternalHudController // TypeDefIndex: 19570
{

	// Fields
	private UIHUDUGC_CountDownReminderView m_View; // 0xC8
	private UGCCountdownReminderHudRepItem m_ViewData; // 0xD0
	private UITimeLabelHelper m_TimeHelper; // 0xD8
	private int m_LastSeconds; // 0xE0

	// Methods

	// RVA: 0x2C4149C Offset: 0x2C4149C VA: 0x2C4149C
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C41548 Offset: 0x2C41548 VA: 0x2C41548 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C4176C Offset: 0x2C4176C VA: 0x2C4176C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C417EC Offset: 0x2C417EC VA: 0x2C417EC
	private void Update() { }

	// RVA: 0x2C41980 Offset: 0x2C41980 VA: 0x2C41980 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2C41C14 Offset: 0x2C41C14 VA: 0x2C41C14 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2C41CA4 Offset: 0x2C41CA4 VA: 0x2C41CA4
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2C41D14 Offset: 0x2C41D14 VA: 0x2C41D14
	private void OnDurationTimeSChanged(int cur) { }

	// RVA: 0x2C42014 Offset: 0x2C42014 VA: 0x2C42014
	private void OnDescriptionChanged(string cur) { }

	// RVA: 0x2C42358 Offset: 0x2C42358 VA: 0x2C42358
	private void OnDescriptionParamsChanged(List<object> cur) { }

	// RVA: 0x2C42150 Offset: 0x2C42150 VA: 0x2C42150
	private string GetText(string key, object[] param) { }

	// RVA: 0x2C424A0 Offset: 0x2C424A0 VA: 0x2C424A0
	private void OnBaseTimeChanged(int cur) { }

	// RVA: 0x2C41E08 Offset: 0x2C41E08 VA: 0x2C41E08
	private void InitTimer() { }

	// RVA: 0x2C42508 Offset: 0x2C42508 VA: 0x2C42508
	public void .ctor() { }

	// RVA: 0x2C42518 Offset: 0x2C42518 VA: 0x2C42518
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C42520 Offset: 0x2C42520 VA: 0x2C42520
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2C42528 Offset: 0x2C42528 VA: 0x2C42528
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2C42530 Offset: 0x2C42530 VA: 0x2C42530
	public void <>iFixBaseProxy_DestroyEntity() { }
}
