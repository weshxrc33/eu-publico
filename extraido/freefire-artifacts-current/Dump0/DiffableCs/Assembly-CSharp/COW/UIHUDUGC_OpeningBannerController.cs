// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIHUDUGC_OpeningBannerController : UIHUDUGC_InternalHudController // TypeDefIndex: 19636
{

	// Fields
	private UIHUDUGC_OpeningBannerView m_View; // 0xC8
	private UGCOpeningBannerHudRepItem m_ViewData; // 0xD0
	private List<UIProgressBar> m_CacheProgressItem; // 0xD8
	private int m_MaxProgress; // 0xE0
	private int m_CurProgress; // 0xE4
	private const int UIMAXPROGRESSCNT = 10;

	// Methods

	// RVA: 0x2C916B0 Offset: 0x2C916B0 VA: 0x2C916B0
	public static ResourceID GetResourceID() { }

	// RVA: 0x2C9175C Offset: 0x2C9175C VA: 0x2C9175C Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x2C91948 Offset: 0x2C91948 VA: 0x2C91948 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x2C919C8 Offset: 0x2C919C8 VA: 0x2C919C8 Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x2C91DF8 Offset: 0x2C91DF8 VA: 0x2C91DF8
	private void OnLocSwitch(bool cur) { }

	// RVA: 0x2C91FB0 Offset: 0x2C91FB0 VA: 0x2C91FB0
	private void OnIconChange(string obj) { }

	// RVA: 0x2C92200 Offset: 0x2C92200 VA: 0x2C92200 Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x2C92284 Offset: 0x2C92284 VA: 0x2C92284
	private string GetLocText(string value) { }

	// RVA: 0x2C92358 Offset: 0x2C92358 VA: 0x2C92358
	private bool IsBlack(Color c) { }

	// RVA: 0x2C92018 Offset: 0x2C92018 VA: 0x2C92018
	private void UpdateIconSprite() { }

	// RVA: 0x2C9243C Offset: 0x2C9243C VA: 0x2C9243C
	private void OnOpenStateChanged(bool cur) { }

	// RVA: 0x2C924AC Offset: 0x2C924AC VA: 0x2C924AC
	private void OnIconSpriteNameChanged(string cur) { }

	// RVA: 0x2C92514 Offset: 0x2C92514 VA: 0x2C92514
	private void OnThemeColorChanged(int cur) { }

	// RVA: 0x2C91E80 Offset: 0x2C91E80 VA: 0x2C91E80
	private void OnTitleTextChanged(string cur) { }

	// RVA: 0x2C91F18 Offset: 0x2C91F18 VA: 0x2C91F18
	private void OnDescTextChanged(string cur) { }

	// RVA: 0x2C92674 Offset: 0x2C92674 VA: 0x2C92674
	private void OnMaxProgressChanged(int cur) { }

	// RVA: 0x2C92B70 Offset: 0x2C92B70 VA: 0x2C92B70
	private void OnCurProgressChanged(int cur) { }

	// RVA: 0x2C92974 Offset: 0x2C92974 VA: 0x2C92974
	private void CalcProgressUI() { }

	// RVA: 0x2C92BDC Offset: 0x2C92BDC VA: 0x2C92BDC
	private void OnProgressIconChanged(string val) { }

	// RVA: 0x2C92C54 Offset: 0x2C92C54 VA: 0x2C92C54
	private void OnProgressIconSpriteNameChanged(string val) { }

	// RVA: 0x2C92CD0 Offset: 0x2C92CD0 VA: 0x2C92CD0
	public void .ctor() { }

	// RVA: 0x2C92D5C Offset: 0x2C92D5C VA: 0x2C92D5C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x2C92D64 Offset: 0x2C92D64 VA: 0x2C92D64
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x2C92D6C Offset: 0x2C92D6C VA: 0x2C92D6C
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x2C92D74 Offset: 0x2C92D74 VA: 0x2C92D74
	public void <>iFixBaseProxy_DestroyEntity() { }
}
