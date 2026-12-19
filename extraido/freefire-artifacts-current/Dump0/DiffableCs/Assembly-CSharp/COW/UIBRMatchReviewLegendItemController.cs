// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIBRMatchReviewLegendItemController : UIBaseController // TypeDefIndex: 16073
{

	// Fields
	private UIBRMatchReviewLegendItemView m_View; // 0xB0
	private EBRMatchReviewLegendType m_Type; // 0xB8
	private bool m_IsOn; // 0xBC

	// Properties
	private UIBRMatchReviewLegendsController LegendsCtrl { get; }
	public EBRMatchReviewLegendType LegendType { get; }
	public bool IsOn { get; }

	// Methods

	// RVA: 0x1C0DBCC Offset: 0x1C0DBCC VA: 0x1C0DBCC
	private UIBRMatchReviewLegendsController get_LegendsCtrl() { }

	// RVA: 0x1C0DC8C Offset: 0x1C0DC8C VA: 0x1C0DC8C
	public static ResourceID GetResourceID() { }

	// RVA: 0x1C0DD38 Offset: 0x1C0DD38 VA: 0x1C0DD38
	public EBRMatchReviewLegendType get_LegendType() { }

	// RVA: 0x1C0DD90 Offset: 0x1C0DD90 VA: 0x1C0DD90
	public bool get_IsOn() { }

	// RVA: 0x1C0DDE8 Offset: 0x1C0DDE8 VA: 0x1C0DDE8 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1C0E014 Offset: 0x1C0E014 VA: 0x1C0E014 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x1C0E074 Offset: 0x1C0E074 VA: 0x1C0E074 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x1C0E0D0 Offset: 0x1C0E0D0 VA: 0x1C0E0D0
	public void SetData(EBRMatchReviewLegendType type, string spriteName, string locKey, bool isOn) { }

	// RVA: 0x1C0E2C4 Offset: 0x1C0E2C4 VA: 0x1C0E2C4
	private void OnToggleClicked() { }

	// RVA: 0x1C0E224 Offset: 0x1C0E224 VA: 0x1C0E224
	private void RefreshToggleVisual() { }

	// RVA: 0x1C0E8A8 Offset: 0x1C0E8A8 VA: 0x1C0E8A8
	public void .ctor() { }

	// RVA: 0x1C0E930 Offset: 0x1C0E930 VA: 0x1C0E930
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x1C0E938 Offset: 0x1C0E938 VA: 0x1C0E938
	public void <>iFixBaseProxy_OnUIClose() { }

	// RVA: 0x1C0E940 Offset: 0x1C0E940 VA: 0x1C0E940
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
