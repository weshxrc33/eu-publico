// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHUDUGC_WalletController : UIHUDUGC_InternalHudController // TypeDefIndex: 22222
{

	// Fields
	private UIHUDUGC_WalletView m_View; // 0xC8
	private UGCWalletHudRepItem m_ViewData; // 0xD0
	private UGCMoneyRepItem m_BindMoneyComponent; // 0xD8

	// Methods

	// RVA: 0x39C37D4 Offset: 0x39C37D4 VA: 0x39C37D4
	public static ResourceID GetResourceID() { }

	// RVA: 0x39C3880 Offset: 0x39C3880 VA: 0x39C3880 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x39C3A1C Offset: 0x39C3A1C VA: 0x39C3A1C Slot: 58
	public override void SetEntityID(string entityID) { }

	// RVA: 0x39C3F0C Offset: 0x39C3F0C VA: 0x39C3F0C Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x39C3F8C Offset: 0x39C3F8C VA: 0x39C3F8C Slot: 59
	public override void DestroyEntity() { }

	// RVA: 0x39C4040 Offset: 0x39C4040 VA: 0x39C4040
	private void OnBindMoneyEntityChangeEvent(string cur) { }

	// RVA: 0x39C40AC Offset: 0x39C40AC VA: 0x39C40AC
	private void OnOffsetChangeEvent(Vector3 cur) { }

	// RVA: 0x39C3C24 Offset: 0x39C3C24 VA: 0x39C3C24
	private void RefreshPosition(Vector3 pos) { }

	// RVA: 0x39C3CD0 Offset: 0x39C3CD0 VA: 0x39C3CD0
	private void BindMoneyEntity(string moneyEntityID) { }

	// RVA: 0x39C4148 Offset: 0x39C4148 VA: 0x39C4148
	private void OnCountChangeEvent(ExactNumber cur) { }

	// RVA: 0x39C423C Offset: 0x39C423C VA: 0x39C423C
	private void OnIconChangeEvent(string cur) { }

	// RVA: 0x39C4354 Offset: 0x39C4354 VA: 0x39C4354
	private void OnColorChangeEvent(int cur) { }

	// RVA: 0x39C4484 Offset: 0x39C4484 VA: 0x39C4484
	private void OnScaleChangeEvent(Vector3 cur) { }

	// RVA: 0x39C4530 Offset: 0x39C4530 VA: 0x39C4530
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x39C4538 Offset: 0x39C4538 VA: 0x39C4538
	private void <OnIconChangeEvent>b__13_0(UIAtlas atlas, string spriteName) { }

	// RVA: 0x39C46AC Offset: 0x39C46AC VA: 0x39C46AC
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x39C46B4 Offset: 0x39C46B4 VA: 0x39C46B4
	public void <>iFixBaseProxy_SetEntityID(string P0) { }

	// RVA: 0x39C46BC Offset: 0x39C46BC VA: 0x39C46BC
	public void <>iFixBaseProxy_OnUIDestroy() { }

	// RVA: 0x39C46C4 Offset: 0x39C46C4 VA: 0x39C46C4
	public void <>iFixBaseProxy_DestroyEntity() { }
}
