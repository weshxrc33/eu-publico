// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
internal class UIHudPOIMissionMapIconController : UIBaseController // TypeDefIndex: 18133
{

	// Fields
	private uint m_POIMissionId; // 0xAC
	private UIHudPOIMissionMapIconView m_View; // 0xB0
	private UIMapUtil.MapOffsetContext m_MapOffsetContext; // 0xB8
	private UITimeLabelHelper m_StartTimer; // 0xC0

	// Methods

	// RVA: 0x264EF6C Offset: 0x264EF6C VA: 0x264EF6C
	public static ResourceID GetResourceID() { }

	// RVA: 0x264F018 Offset: 0x264F018 VA: 0x264F018 Slot: 26
	protected override void OnUIInit() { }

	// RVA: 0x264F2F0 Offset: 0x264F2F0 VA: 0x264F2F0
	public void SetData(uint poimissionId, UIMapUtil.MapOffsetContext mapOffsetContex) { }

	// RVA: 0x264FB44 Offset: 0x264FB44 VA: 0x264FB44
	private void Update() { }

	// RVA: 0x264FD70 Offset: 0x264FD70 VA: 0x264FD70
	private void OnTimerFinish() { }

	// RVA: 0x264FDE4 Offset: 0x264FDE4 VA: 0x264FDE4
	public void SetIconRotation(Quaternion rotation) { }

	// RVA: 0x264FF10 Offset: 0x264FF10 VA: 0x264FF10
	public void SetIconScale(Vector3 scale) { }

	// RVA: 0x26500AC Offset: 0x26500AC VA: 0x26500AC
	public Transform GetIconTransform() { }

	// RVA: 0x2650194 Offset: 0x2650194 VA: 0x2650194
	protected void OnPOIMissionOwnerChanged() { }

	// RVA: 0x26502C8 Offset: 0x26502C8 VA: 0x26502C8
	protected void OnPOIMissionStart() { }

	// RVA: 0x26503FC Offset: 0x26503FC VA: 0x26503FC
	protected void OnPOIMissionStateChanged(uint poimissionId) { }

	// RVA: 0x265053C Offset: 0x265053C VA: 0x265053C
	protected void OnPOIMissionModelShowChanged(uint poimissionId) { }

	// RVA: 0x264F734 Offset: 0x264F734 VA: 0x264F734
	protected void RefreshState(LevelObjectPOIMission poimission) { }

	// RVA: 0x26507DC Offset: 0x26507DC VA: 0x26507DC
	private void RefreshCirclePosition(LevelObjectPOIMission poimission) { }

	// RVA: 0x265067C Offset: 0x265067C VA: 0x265067C
	protected void RefreshIconState(LevelObjectPOIMission poimission) { }

	// RVA: 0x264FC4C Offset: 0x264FC4C VA: 0x264FC4C
	private void RefreshOccupyProgress() { }

	// RVA: 0x2650960 Offset: 0x2650960 VA: 0x2650960
	private void RefreshOccupyProgressBar(LevelObjectPOIMission poimission) { }

	// RVA: 0x2650B24 Offset: 0x2650B24 VA: 0x2650B24
	private LevelOccupyPoint GetBindOccupyPoint(uint poimissionId) { }

	// RVA: 0x2650DD0 Offset: 0x2650DD0 VA: 0x2650DD0
	public void .ctor() { }

	// RVA: 0x2650E58 Offset: 0x2650E58 VA: 0x2650E58
	public void <>iFixBaseProxy_OnUIInit() { }
}
