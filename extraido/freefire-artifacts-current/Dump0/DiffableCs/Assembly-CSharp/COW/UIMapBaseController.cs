// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIMapBaseController : UIBaseController // TypeDefIndex: 18032
{

	// Fields
	protected UIMapContentController m_MapContentCtrl; // 0xB0
	protected UIMapContentController m_ExtraMapContentCtrl; // 0xB8

	// Methods

	// RVA: 0x2605784 Offset: 0x2605784 VA: 0x2605784 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x26057E8 Offset: 0x26057E8 VA: 0x26057E8
	protected void InitMapContent(Transform tr, UIMapUtil.EMapType mapType = 0) { }

	// RVA: 0x26059E8 Offset: 0x26059E8 VA: 0x26059E8 Slot: 56
	protected virtual UIMapContentController OpenMapContentController(Transform tr) { }

	// RVA: 0x2605AC8 Offset: 0x2605AC8 VA: 0x2605AC8
	protected void InitExtraMapContent(Transform tr, UIMapUtil.EMapType mapType) { }

	// RVA: 0x2605CF8 Offset: 0x2605CF8 VA: 0x2605CF8 Slot: 57
	protected virtual void RegisterEvents() { }

	// RVA: 0x2605F4C Offset: 0x2605F4C VA: 0x2605F4C Slot: 58
	protected virtual void UnRegisterEvents() { }

	// RVA: 0x26061A0 Offset: 0x26061A0 VA: 0x26061A0 Slot: 59
	internal virtual void OnObservePlayer(StartObserveTargetContext ctx) { }

	// RVA: 0x2606204 Offset: 0x2606204 VA: 0x2606204 Slot: 60
	protected virtual void OnObserverTargetChange() { }

	// RVA: 0x26062EC Offset: 0x26062EC VA: 0x26062EC Slot: 61
	protected virtual void OnPlayerHPChanged(GEvent data) { }

	// RVA: 0x2606350 Offset: 0x2606350 VA: 0x2606350 Slot: 62
	internal virtual void OnLocalPlayerSwitch(OnSwitchLocalPlayerContext ctx) { }

	// RVA: 0x260649C Offset: 0x260649C VA: 0x260649C Slot: 63
	public virtual float GetMapScale() { }

	// RVA: 0x26064FC Offset: 0x26064FC VA: 0x26064FC Slot: 64
	public virtual UIMapContentController CurrentActiveGetMapContentCtrl() { }

	// RVA: 0x26065E8 Offset: 0x26065E8 VA: 0x26065E8 Slot: 65
	protected virtual void OnMapOffsetUpdateCallBack() { }

	// RVA: 0x2606644 Offset: 0x2606644 VA: 0x2606644
	public void UpdateRadarPreScan(bool show, float scanSize, Vector3 position) { }

	// RVA: 0x26067F8 Offset: 0x26067F8 VA: 0x26067F8
	public void .ctor() { }

	// RVA: 0x2606880 Offset: 0x2606880 VA: 0x2606880
	public void <>iFixBaseProxy_OnUIInit() { }
}
