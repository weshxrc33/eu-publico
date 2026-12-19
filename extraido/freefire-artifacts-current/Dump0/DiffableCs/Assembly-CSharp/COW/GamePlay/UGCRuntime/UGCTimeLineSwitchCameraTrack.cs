// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCTimeLineSwitchCameraTrack : UGCTimeLineTrackBase // TypeDefIndex: 38498
{

	// Fields
	private UGCLogicEntity m_CameraEntity; // 0x58
	private UGCLogicEntity m_DefaultCameraEntity; // 0x60

	// Properties
	public override bool IsDisable { get; set; }

	// Methods

	// RVA: 0x700E6EC Offset: 0x700E6EC VA: 0x700E6EC
	public void .ctor() { }

	// RVA: 0x700E78C Offset: 0x700E78C VA: 0x700E78C Slot: 38
	public override void OnStart() { }

	// RVA: 0x700EA04 Offset: 0x700EA04 VA: 0x700EA04
	private void ReadKeyFrameDataParameter(KIBACJOLFED keyFrameData) { }

	// RVA: 0x700EC44 Offset: 0x700EC44 VA: 0x700EC44
	private void SwitchCamera(UGCLogicEntity basicCamera) { }

	// RVA: 0x700EF48 Offset: 0x700EF48 VA: 0x700EF48 Slot: 42
	protected override void OnKeyFrameEnter(KIBACJOLFED keyFrameData) { }

	// RVA: 0x700EFC0 Offset: 0x700EFC0 VA: 0x700EFC0 Slot: 43
	protected override void OnKeyFrameLeave(KIBACJOLFED keyFrameData) { }

	// RVA: 0x700F1FC Offset: 0x700F1FC VA: 0x700F1FC Slot: 28
	public override void Destroy() { }

	// RVA: 0x700F278 Offset: 0x700F278 VA: 0x700F278 Slot: 25
	public override bool get_IsDisable() { }

	// RVA: 0x700F300 Offset: 0x700F300 VA: 0x700F300 Slot: 26
	public override void set_IsDisable(bool value) { }

	// RVA: 0x700F388 Offset: 0x700F388 VA: 0x700F388
	public void <>iFixBaseProxy_OnStart() { }

	// RVA: 0x700F3F8 Offset: 0x700F3F8 VA: 0x700F3F8
	public void <>iFixBaseProxy_OnKeyFrameEnter(KIBACJOLFED P0) { }

	// RVA: 0x700F45C Offset: 0x700F45C VA: 0x700F45C
	public void <>iFixBaseProxy_OnKeyFrameLeave(KIBACJOLFED P0) { }

	// RVA: 0x700F4C0 Offset: 0x700F4C0 VA: 0x700F4C0
	public void <>iFixBaseProxy_Destroy() { }

	// RVA: 0x700F4C4 Offset: 0x700F4C4 VA: 0x700F4C4
	public bool <>iFixBaseProxy_get_IsDisable() { }

	// RVA: 0x700F524 Offset: 0x700F524 VA: 0x700F524
	public void <>iFixBaseProxy_set_IsDisable(bool P0) { }
}
