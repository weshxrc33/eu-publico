// Dll : Assembly-CSharp.dll
// Namespace: COW.GamePlay.UGCRuntime
public class UGCTimeLineFilterTrack : UGCTimeLineTrackBase // TypeDefIndex: 38496
{

	// Fields
	public const GAEAOKPPCHL TrackType = 11;
	private const string KEY_PHOTO_FILTER = "PhotoFilter";
	private LFEDKCGBGJE m_PhotoFilter; // 0x58
	private LEHFFOCKMGB m_SavedData; // 0x60
	private bool m_Overriding; // 0x68

	// Properties
	public override bool IsDisable { get; set; }

	// Methods

	// RVA: 0x700C3DC Offset: 0x700C3DC VA: 0x700C3DC
	public void .ctor() { }

	// RVA: 0x700C47C Offset: 0x700C47C VA: 0x700C47C
	private LEHFFOCKMGB ReadFilterData(KIBACJOLFED keyFrameData) { }

	// RVA: 0x700C874 Offset: 0x700C874 VA: 0x700C874 Slot: 42
	protected override void OnKeyFrameEnter(KIBACJOLFED keyFrameData) { }

	// RVA: 0x700CA5C Offset: 0x700CA5C VA: 0x700CA5C Slot: 43
	protected override void OnKeyFrameLeave(KIBACJOLFED keyFrameData) { }

	// RVA: 0x700CBBC Offset: 0x700CBBC VA: 0x700CBBC Slot: 39
	public override void OnEnd() { }

	// RVA: 0x700CC24 Offset: 0x700CC24 VA: 0x700CC24 Slot: 28
	public override void Destroy() { }

	// RVA: 0x700CC8C Offset: 0x700CC8C VA: 0x700CC8C Slot: 25
	public override bool get_IsDisable() { }

	// RVA: 0x700CD74 Offset: 0x700CD74 VA: 0x700CD74 Slot: 26
	public override void set_IsDisable(bool value) { }

	// RVA: 0x700C930 Offset: 0x700C930 VA: 0x700C930
	private void ApplyFilter(LEHFFOCKMGB data) { }

	// RVA: 0x700CB08 Offset: 0x700CB08 VA: 0x700CB08
	private void RestoreSceneFilter() { }

	// RVA: 0x700CEE4 Offset: 0x700CEE4 VA: 0x700CEE4
	public void <>iFixBaseProxy_OnKeyFrameEnter(KIBACJOLFED P0) { }

	// RVA: 0x700CF48 Offset: 0x700CF48 VA: 0x700CF48
	public void <>iFixBaseProxy_OnKeyFrameLeave(KIBACJOLFED P0) { }

	// RVA: 0x700CFAC Offset: 0x700CFAC VA: 0x700CFAC
	public void <>iFixBaseProxy_OnEnd() { }

	// RVA: 0x700CFB0 Offset: 0x700CFB0 VA: 0x700CFB0
	public void <>iFixBaseProxy_Destroy() { }

	// RVA: 0x700CFB4 Offset: 0x700CFB4 VA: 0x700CFB4
	public bool <>iFixBaseProxy_get_IsDisable() { }

	// RVA: 0x700D014 Offset: 0x700D014 VA: 0x700D014
	public void <>iFixBaseProxy_set_IsDisable(bool P0) { }
}
