// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay
[RequireComponent]
public class LevelHotzone : BaseLevelObject, IEventContext // TypeDefIndex: 35562
{

	// Fields
	public string hotzoneName; // 0x138
	public string hotzoneNameLoc; // 0x140
	public float radius; // 0x148
	public float duration; // 0x14C
	public CapsuleCollider capCollider; // 0x150
	private FAFEIFMPMJF MMIPPDBGNML; // 0x158
	private VFXZone IEIFFEGOPDG; // 0x160
	private DMHHKECPEKI KKOCHDIACKL; // 0x168
	private JOEJJJBOEON KAJJGMBFHAP; // 0x170

	// Properties
	public FAFEIFMPMJF PEFNALAFAGK { get; }

	// Methods

	// RVA: 0x63DC3B4 Offset: 0x63DC3B4 VA: 0x63DC3B4
	public FAFEIFMPMJF get_HotZoneType() { }

	// RVA: 0x63DC40C Offset: 0x63DC40C VA: 0x63DC40C Slot: 68
	protected override string GetObjectTag() { }

	// RVA: 0x63DC494 Offset: 0x63DC494 VA: 0x63DC494 Slot: 20
	protected override void OnStart() { }

	// RVA: 0x63DC530 Offset: 0x63DC530 VA: 0x63DC530 Slot: 73
	public override void SyncAction(object[] MKMFPEHLKJD) { }

	// RVA: 0x63DD068 Offset: 0x63DD068 VA: 0x63DD068 Slot: 18
	public override bool Recycle() { }

	// RVA: 0x63DCE84 Offset: 0x63DCE84 VA: 0x63DCE84
	public void _Recycle() { }

	// RVA: 0x63DD1F4 Offset: 0x63DD1F4 VA: 0x63DD1F4 Slot: 22
	public override void OnRecycle() { }

	// RVA: 0x63DCB9C Offset: 0x63DCB9C VA: 0x63DCB9C
	private void OBKNKFCNADK() { }

	// RVA: 0x63DD170 Offset: 0x63DD170 VA: 0x63DD170
	public void DestroyBlueCircleDisplay() { }

	// RVA: 0x63DD260 Offset: 0x63DD260 VA: 0x63DD260
	private void BLJBDLAFMEB() { }

	// RVA: 0x63DD418 Offset: 0x63DD418 VA: 0x63DD418
	private void Update() { }

	// RVA: 0x63DD478 Offset: 0x63DD478 VA: 0x63DD478
	public void .ctor() { }

	// RVA: 0x63DD488 Offset: 0x63DD488 VA: 0x63DD488
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x63DD490 Offset: 0x63DD490 VA: 0x63DD490
	public void <>iFixBaseProxy_SyncAction(object[] P0) { }

	// RVA: 0x63DD498 Offset: 0x63DD498 VA: 0x63DD498
	public bool <>iFixBaseProxy_Recycle() { }

	// RVA: 0x63DD4A0 Offset: 0x63DD4A0 VA: 0x63DD4A0
	public void <>iFixBaseProxy_OnRecycle() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum CGJKFOMMNFL // TypeDefIndex: 35561
{

	// Fields
	public int value__; // 0x0
	public const LevelHotzone.CGJKFOMMNFL SYNC = 0;
	public const LevelHotzone.CGJKFOMMNFL DISMISS = 1;
}
