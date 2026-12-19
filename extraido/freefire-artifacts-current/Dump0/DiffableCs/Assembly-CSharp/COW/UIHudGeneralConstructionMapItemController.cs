// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudGeneralConstructionMapItemController : UIBaseController // TypeDefIndex: 21419
{

	// Fields
	private Color DefaultColor; // 0xAC
	private Color TeammateColor; // 0xBC
	private Color COLORUSED; // 0xCC
	private Color EmemyColor; // 0xDC
	private UIHudGeneralConstructionMapItemView m_View; // 0xF0
	private uint m_ObjectID; // 0xF8
	private DJPPHMNBDGN m_ObjectType; // 0xFC
	private bool m_DuringFlash; // 0x100
	private Vector3 m_WorldPos; // 0x104
	private uint m_DelayID; // 0x110

	// Properties
	public Vector3 WorldPos { get; }

	// Methods

	// RVA: 0x357B488 Offset: 0x357B488 VA: 0x357B488
	public Vector3 get_WorldPos() { }

	// RVA: 0x357B4F4 Offset: 0x357B4F4 VA: 0x357B4F4
	public static ResourceID GetResourceID() { }

	// RVA: 0x357B5A0 Offset: 0x357B5A0 VA: 0x357B5A0 Slot: 12
	public override bool RecyleDontDestroy() { }

	// RVA: 0x357B600 Offset: 0x357B600 VA: 0x357B600 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x357B7C4 Offset: 0x357B7C4 VA: 0x357B7C4 Slot: 31
	protected override void OnUIClose() { }

	// RVA: 0x357B980 Offset: 0x357B980 VA: 0x357B980
	public void SetViewData(GEventLevelMapIconEvent gEvent) { }

	// RVA: 0x357BE5C Offset: 0x357BE5C VA: 0x357BE5C
	private void ShowPantherTruckIcon(HMGPJFPFGNN playerID) { }

	// RVA: 0x357BC58 Offset: 0x357BC58 VA: 0x357BC58
	private void ShowIcon(string name) { }

	// RVA: 0x357BDD4 Offset: 0x357BDD4 VA: 0x357BDD4
	private void ShowMapScanMachineIcon(GEventLevelMapIconEvent gEvent) { }

	// RVA: 0x357C178 Offset: 0x357C178 VA: 0x357C178
	private void RefreshMapScanMachineIcon(HMGPJFPFGNN playerID) { }

	// RVA: 0x357C540 Offset: 0x357C540 VA: 0x357C540
	public void SwitchObserver(HMGPJFPFGNN playerID) { }

	// RVA: 0x357C618 Offset: 0x357C618 VA: 0x357C618
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x357C794 Offset: 0x357C794 VA: 0x357C794
	private bool NeedBigMapMark() { }

	// RVA: 0x357C7F4 Offset: 0x357C7F4 VA: 0x357C7F4
	public bool NeedTrackSearch() { }

	// RVA: 0x357C854 Offset: 0x357C854 VA: 0x357C854
	public uint GetObjectID() { }

	// RVA: 0x357C8AC Offset: 0x357C8AC VA: 0x357C8AC
	public DJPPHMNBDGN GetObjectType() { }

	// RVA: 0x357C904 Offset: 0x357C904 VA: 0x357C904
	public void Flash() { }

	// RVA: 0x357B888 Offset: 0x357B888 VA: 0x357B888
	public void StopTween() { }

	// RVA: 0x357CA74 Offset: 0x357CA74 VA: 0x357CA74
	public void .ctor() { }

	// RVA: 0x357CB58 Offset: 0x357CB58 VA: 0x357CB58
	public bool <>iFixBaseProxy_RecyleDontDestroy() { }

	// RVA: 0x357CB60 Offset: 0x357CB60 VA: 0x357CB60
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x357CB68 Offset: 0x357CB68 VA: 0x357CB68
	public void <>iFixBaseProxy_OnUIClose() { }
}
