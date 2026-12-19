// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudSupplementShopController : UIHudInGameShopV2Controller // TypeDefIndex: 17193
{

	// Fields
	[CompilerGenerated]
	private uint <StationID>k__BackingField; // 0x1F0

	// Properties
	public uint StationID { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x21318A8 Offset: 0x21318A8 VA: 0x21318A8
	public uint get_StationID() { }

	[CompilerGenerated]
	// RVA: 0x21318B0 Offset: 0x21318B0 VA: 0x21318B0
	private void set_StationID(uint value) { }

	// RVA: 0x21318B8 Offset: 0x21318B8 VA: 0x21318B8
	public static ResourceID GetResourceID() { }

	// RVA: 0x2131964 Offset: 0x2131964 VA: 0x2131964 Slot: 13
	public override bool IsSuspendingEnabled() { }

	// RVA: 0x21319C0 Offset: 0x21319C0 VA: 0x21319C0
	public void RequestStation(uint stationID) { }

	// RVA: 0x2131AA8 Offset: 0x2131AA8 VA: 0x2131AA8
	public void OnShopInfo(ILABMLKAAII msg) { }

	// RVA: 0x2131F94 Offset: 0x2131F94 VA: 0x2131F94
	private LevelSupplementShop GetStation() { }

	// RVA: 0x2131C5C Offset: 0x2131C5C VA: 0x2131C5C
	private bool CanUseStation() { }

	// RVA: 0x2131DA4 Offset: 0x2131DA4 VA: 0x2131DA4
	private void UpdateStationTitle() { }

	// RVA: 0x2132090 Offset: 0x2132090 VA: 0x2132090
	private void Update() { }

	// RVA: 0x2131D34 Offset: 0x2131D34 VA: 0x2131D34
	public void CloseStation() { }

	// RVA: 0x2132148 Offset: 0x2132148 VA: 0x2132148 Slot: 58
	protected override void OnInGameShopHide() { }

	// RVA: 0x21321B0 Offset: 0x21321B0 VA: 0x21321B0 Slot: 64
	protected override void UpdateShopBackground() { }

	// RVA: 0x213226C Offset: 0x213226C VA: 0x213226C Slot: 65
	internal override NOKHDOJBDMI BuildInGameShopBuyReqMessage() { }

	// RVA: 0x21322E0 Offset: 0x21322E0 VA: 0x21322E0
	public void .ctor() { }

	// RVA: 0x2132368 Offset: 0x2132368 VA: 0x2132368
	public bool <>iFixBaseProxy_IsSuspendingEnabled() { }

	// RVA: 0x2132370 Offset: 0x2132370 VA: 0x2132370
	public void <>iFixBaseProxy_OnInGameShopHide() { }

	// RVA: 0x2132378 Offset: 0x2132378 VA: 0x2132378
	public void <>iFixBaseProxy_UpdateShopBackground() { }

	// RVA: 0x2132380 Offset: 0x2132380 VA: 0x2132380
	public NOKHDOJBDMI <>iFixBaseProxy_BuildInGameShopBuyReqMessage() { }
}
