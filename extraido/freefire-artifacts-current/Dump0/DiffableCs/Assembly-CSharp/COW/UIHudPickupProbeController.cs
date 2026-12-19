// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPickupProbeController : UIBaseController // TypeDefIndex: 21775
{

	// Fields
	private UIHudPickupProbeView m_View; // 0xB0
	private readonly List<UIHudPickupProbeItemController> m_ItemControllers; // 0xB8
	private readonly Dictionary<uint, uint> m_ItemDataIDs; // 0xC0
	private uint m_ProbeID; // 0xC8
	private const string ANIM_IN = "UIFX_UIHudPickupProbe_In";
	private const string ANIM_OUT = "UIFX_UIHudPickupProbe_Out";
	private const string TITLE_KEY_DEFAULT = "T_56_YH_PICKUPPROBE_CHOOSE";
	private const string TITLE_KEY_NO_PICK = "T_56_YH_PICKUPPROBE_NOPICK";
	private Animation m_Animation; // 0xD0
	private uint m_HideDelayCall; // 0xD8
	private string m_TitleKey; // 0xE0

	// Properties
	public uint ProbeID { get; }

	// Methods

	// RVA: 0x37A01D8 Offset: 0x37A01D8 VA: 0x37A01D8
	public uint get_ProbeID() { }

	// RVA: 0x37A0230 Offset: 0x37A0230 VA: 0x37A0230
	public static ResourceID GetResourceID() { }

	// RVA: 0x37A02E4 Offset: 0x37A02E4 VA: 0x37A02E4 Slot: 13
	public override bool IsSuspendingEnabled() { }

	// RVA: 0x37A0340 Offset: 0x37A0340 VA: 0x37A0340 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x37A06A0 Offset: 0x37A06A0 VA: 0x37A06A0 Slot: 33
	protected override void OnUIDestroy() { }

	// RVA: 0x37A0ACC Offset: 0x37A0ACC VA: 0x37A0ACC
	public void RequestProbe(uint probeID) { }

	// RVA: 0x37A0C24 Offset: 0x37A0C24 VA: 0x37A0C24
	public void OnProbeInfo(PickupProbeInfoData data) { }

	// RVA: 0x37A18E0 Offset: 0x37A18E0 VA: 0x37A18E0
	public void OnPickupResult(PickupProbePickupResultData data) { }

	// RVA: 0x37A1530 Offset: 0x37A1530 VA: 0x37A1530
	public void CloseProbe(bool notifyServer = true) { }

	// RVA: 0x37A1BF0 Offset: 0x37A1BF0 VA: 0x37A1BF0
	private void HideWithAnimation() { }

	// RVA: 0x37A1EAC Offset: 0x37A1EAC VA: 0x37A1EAC
	private void OnHideAnimationFinished() { }

	// RVA: 0x37A09DC Offset: 0x37A09DC VA: 0x37A09DC
	private void CancelHideDelay() { }

	// RVA: 0x37A1F1C Offset: 0x37A1F1C VA: 0x37A1F1C
	private void Update() { }

	// RVA: 0x37A1240 Offset: 0x37A1240 VA: 0x37A1240
	private bool CanUseProbe() { }

	// RVA: 0x37A13B8 Offset: 0x37A13B8 VA: 0x37A13B8
	private bool IsWithinPanelCloseDistance() { }

	// RVA: 0x37A1FAC Offset: 0x37A1FAC VA: 0x37A1FAC
	private void OnCloseClicked(GameObject clickedObject) { }

	// RVA: 0x37A2018 Offset: 0x37A2018 VA: 0x37A2018
	private void OnLocalPlayerBeHit(LocalplayerBehitContext context) { }

	// RVA: 0x37A1668 Offset: 0x37A1668 VA: 0x37A1668
	private void SetTitle(string key) { }

	// RVA: 0x37A0850 Offset: 0x37A0850 VA: 0x37A0850
	private void ClearItems() { }

	// RVA: 0x37A1A64 Offset: 0x37A1A64 VA: 0x37A1A64
	private static void PlayPickupSound(uint itemDataID) { }

	// RVA: 0x37A2218 Offset: 0x37A2218 VA: 0x37A2218
	public void .ctor() { }

	// RVA: 0x37A2324 Offset: 0x37A2324 VA: 0x37A2324
	public bool <>iFixBaseProxy_IsSuspendingEnabled() { }

	// RVA: 0x37A232C Offset: 0x37A232C VA: 0x37A232C
	public void <>iFixBaseProxy_OnUIInit() { }

	// RVA: 0x37A2334 Offset: 0x37A2334 VA: 0x37A2334
	public void <>iFixBaseProxy_OnUIDestroy() { }
}
