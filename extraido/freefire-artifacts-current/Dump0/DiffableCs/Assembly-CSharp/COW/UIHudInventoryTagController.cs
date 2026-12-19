// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudInventoryTagController : UIBaseController // TypeDefIndex: 21541
{

	// Fields
	private Camera m_Camera; // 0xB0
	private UICamera m_UICamera; // 0xB8
	private float dist; // 0xC0
	public string TagDesc; // 0xC8
	public int MinLabelWidth; // 0xD0
	public int MaxLabelWidth; // 0xD4
	public bool m_IsPressing; // 0xD8
	private UIHudInventoryTagView m_View; // 0xE0

	// Methods

	// RVA: 0x362CE40 Offset: 0x362CE40 VA: 0x362CE40
	public static ResourceID GetResourceID() { }

	// RVA: 0x362CEEC Offset: 0x362CEEC VA: 0x362CEEC
	public static bool KillCamDontDestroy() { }

	// RVA: 0x362CF38 Offset: 0x362CF38 VA: 0x362CF38 Slot: 11
	public override bool KillCamRecyleDontDestroy() { }

	// RVA: 0x362CF98 Offset: 0x362CF98 VA: 0x362CF98 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x362D114 Offset: 0x362D114 VA: 0x362D114 Slot: 27
	public override void OnUIReInit() { }

	// RVA: 0x362D488 Offset: 0x362D488 VA: 0x362D488 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x362D564 Offset: 0x362D564 VA: 0x362D564
	public void Reset() { }

	// RVA: 0x362D62C Offset: 0x362D62C VA: 0x362D62C
	public void OnRecycle() { }

	// RVA: 0x362D688 Offset: 0x362D688 VA: 0x362D688
	public void OnReInit() { }

	[IDTag(0)]
	// RVA: 0x362D6DC Offset: 0x362D6DC VA: 0x362D6DC
	public void SetViewData(WeaponTagInfoData data, UIHudInventoryTagController.UIType uiType = 0) { }

	[IDTag(1)]
	// RVA: 0x362D97C Offset: 0x362D97C VA: 0x362D97C
	public void SetViewData(CHJDJHMPOJG data) { }

	// RVA: 0x362DAF4 Offset: 0x362DAF4 VA: 0x362DAF4
	public UIButton GetBtnForGuide() { }

	// RVA: 0x362DB5C Offset: 0x362DB5C VA: 0x362DB5C
	public UIWidget GetWidgetForGuide() { }

	// RVA: 0x362DBC4 Offset: 0x362DBC4 VA: 0x362DBC4
	public float GetTagLeftPosX() { }

	// RVA: 0x362DC5C Offset: 0x362DC5C VA: 0x362DC5C
	private bool CheckPos(Vector2 pos) { }

	// RVA: 0x362DF10 Offset: 0x362DF10 VA: 0x362DF10
	private bool CheckPcTouch(Vector3 pos) { }

	// RVA: 0x362DFA8 Offset: 0x362DFA8 VA: 0x362DFA8
	private void OnPress() { }

	// RVA: 0x362E00C Offset: 0x362E00C VA: 0x362E00C
	private void OnRelease() { }

	// RVA: 0x362E06C Offset: 0x362E06C VA: 0x362E06C
	private void TryGetCameraComponent() { }

	// RVA: 0x362E1C4 Offset: 0x362E1C4 VA: 0x362E1C4
	private void Update() { }

	// RVA: 0x362E34C Offset: 0x362E34C VA: 0x362E34C
	public void .ctor() { }

	// RVA: 0x362E404 Offset: 0x362E404 VA: 0x362E404
	public bool <>iFixBaseProxy_KillCamRecyleDontDestroy() { }

	// RVA: 0x362E40C Offset: 0x362E40C VA: 0x362E40C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x362E414 Offset: 0x362E414 VA: 0x362E414
	public void <>iFixBaseProxy_OnUIReInit() { }

	// RVA: 0x362E41C Offset: 0x362E41C VA: 0x362E41C
	public void <>iFixBaseProxy_OnUIDestroy() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum UIType // TypeDefIndex: 21540
{

	// Fields
	public int value__; // 0x0
	public const UIHudInventoryTagController.UIType None = 0;
	public const UIHudInventoryTagController.UIType NewCSShopWeaponDetail = 1;
	public const UIHudInventoryTagController.UIType Inventory = 2;
	public const UIHudInventoryTagController.UIType InGameShopItemDesc = 3;
}
