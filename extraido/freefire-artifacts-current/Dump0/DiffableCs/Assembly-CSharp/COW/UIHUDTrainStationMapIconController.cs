// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class UIHUDTrainStationMapIconController : UIBaseController // TypeDefIndex: 16606
{

	// Fields
	private UIHUDTrainStationMapIconView m_View; // 0xB0
	private PCIHFCGDGOM m_StationState; // 0xB8
	private DJPPHMNBDGN m_LevelObjectType; // 0xBC
	private uint m_LevelObjectID; // 0xC0
	private UITimeLabelHelper m_TimeLabelHelper; // 0xC8
	private uint m_DelayShowReviveZoneTicket; // 0xD0

	// Properties
	private bool IsTrainArrived { get; }

	// Methods

	// RVA: 0x1E5582C Offset: 0x1E5582C VA: 0x1E5582C
	private bool get_IsTrainArrived() { }

	// RVA: 0x1E55898 Offset: 0x1E55898 VA: 0x1E55898
	public static ResourceID GetResourceID() { }

	// RVA: 0x1E55944 Offset: 0x1E55944 VA: 0x1E55944 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x1E55B40 Offset: 0x1E55B40 VA: 0x1E55B40
	public void InitLevelObjectInfo(DJPPHMNBDGN levelObjectType, uint levelObjectID) { }

	// RVA: 0x1E55BBC Offset: 0x1E55BBC VA: 0x1E55BBC
	public uint GetLevelObjectID() { }

	// RVA: 0x1E55C14 Offset: 0x1E55C14 VA: 0x1E55C14
	public DJPPHMNBDGN GetLevelObjectType() { }

	// RVA: 0x1E55C6C Offset: 0x1E55C6C VA: 0x1E55C6C
	public void RefreshData(EighthTrainStation station, bool isHalfJoinOrReEnter) { }

	// RVA: 0x1E561C0 Offset: 0x1E561C0 VA: 0x1E561C0
	private void DelayShowReviveZoneRoot() { }

	// RVA: 0x1E55FD4 Offset: 0x1E55FD4 VA: 0x1E55FD4
	private void RefreshStateShow() { }

	// RVA: 0x1E562F4 Offset: 0x1E562F4 VA: 0x1E562F4
	private void Update() { }

	// RVA: 0x1E56444 Offset: 0x1E56444 VA: 0x1E56444
	public bool CheckPositionInArea(Vector3 position) { }

	// RVA: 0x1E56550 Offset: 0x1E56550 VA: 0x1E56550
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x1E565F0 Offset: 0x1E565F0 VA: 0x1E565F0
	private void <DelayShowReviveZoneRoot>b__14_0() { }

	// RVA: 0x1E56614 Offset: 0x1E56614 VA: 0x1E56614
	public void <>iFixBaseProxy_OnUIInit() { }
}
