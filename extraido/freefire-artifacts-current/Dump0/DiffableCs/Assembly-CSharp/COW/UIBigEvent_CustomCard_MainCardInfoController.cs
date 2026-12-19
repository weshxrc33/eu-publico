// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBigEvent_CustomCard_MainCardInfoController : UICustomCardBaseInfoController // TypeDefIndex: 14862
{

	// Fields
	private UIBigEvent_CustomCard_MainCardInfoView m_View; // 0xF0
	private UIModelBigEventTemplate m_UIModelBigEventTemplate; // 0xF8
	private UIModelBigEvent_CustomCard m_UIModelCustomCard; // 0x100
	private float m_delay; // 0x108
	private uint m_AnimDelayKey; // 0x10C
	private ResourceID m_AppearEffectVFXResID; // 0x110
	private GameObject m_AppearEffectVFXGO; // 0x118
	private const string ENTER_ANIM = "UIFX_Ui_CustomCard_MainCard_In";

	// Methods

	// RVA: 0x1772F20 Offset: 0x1772F20 VA: 0x1772F20
	public static ResourceID GetResourceID() { }

	// RVA: 0x1772FCC Offset: 0x1772FCC VA: 0x1772FCC Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1773310 Offset: 0x1773310 VA: 0x1773310 Slot: 29
	protected override void OnUIOpenAsChild() { }

	// RVA: 0x177343C Offset: 0x177343C VA: 0x177343C Slot: 32
	protected override void OnUIDestory() { }

	// RVA: 0x17735D4 Offset: 0x17735D4 VA: 0x17735D4
	public void InitAnim(float delay) { }

	// RVA: 0x1773740 Offset: 0x1773740 VA: 0x1773740
	private void OnPlayEnterAnim() { }

	// RVA: 0x1773A94 Offset: 0x1773A94 VA: 0x1773A94 Slot: 56
	public override void SetViewData(object data, int data_index) { }

	// RVA: 0x1774030 Offset: 0x1774030 VA: 0x1774030 Slot: 67
	protected override string GetCdnUrl() { }

	// RVA: 0x177413C Offset: 0x177413C VA: 0x177413C
	private void OnClickWishBtn() { }

	// RVA: 0x17742AC Offset: 0x17742AC VA: 0x17742AC
	private void OnClickCardBtn() { }

	// RVA: 0x17743A0 Offset: 0x17743A0 VA: 0x17743A0
	public void .ctor() { }

	// RVA: 0x1774414 Offset: 0x1774414 VA: 0x1774414
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x177441C Offset: 0x177441C VA: 0x177441C
	public void <>iFixBaseProxy_OnUIOpenAsChild() { }

	// RVA: 0x1774424 Offset: 0x1774424 VA: 0x1774424
	public void <>iFixBaseProxy_OnUIDestory() { }

	// RVA: 0x177442C Offset: 0x177442C VA: 0x177442C
	public void <>iFixBaseProxy_SetViewData(object P0, int P1) { }

	// RVA: 0x1774434 Offset: 0x1774434 VA: 0x1774434
	public string <>iFixBaseProxy_GetCdnUrl() { }
}
