// Dll : Assembly-CSharp.dll
// Namespace: COW
public class UIModelUGCTimelineEditData : UIBaseModel // TypeDefIndex: 27402
{

	// Fields
	private CGJJCNHMOFI m_EditorAssetDataList; // 0x20
	private Dictionary<string, CGIAJEFBIAM> m_UGCTimelineDataMap; // 0x28
	public int SelectedEditorDataIndex; // 0x30
	private Dictionary<int, SceneEditTimelineInspector> m_TimelineInspectorCfg; // 0x38
	private Dictionary<int, UGCTimelineEditTracksConfig> m_TimelineTracksCfg; // 0x40
	private List<UGCTimelineEditRule> m_TimelineTipsCfg; // 0x48
	private uint mTimelineTrackEditTime; // 0x50
	private uint mTimelineSceneEditTime; // 0x54
	private ulong mTrackEditStartTime; // 0x58
	private ulong mSceneEditStartTime; // 0x60
	private ulong mTimelineCameraTrackFpvStartTime; // 0x68
	private ulong mTimelineCameraTrackFpvEditDuration; // 0x70
	private ulong mTimelineCameraTrackNormalStartTime; // 0x78
	private ulong mTimelineCameraTrackNormalEditDuration; // 0x80
	private ulong TimelineAudiencePersBtnCnt; // 0x88

	// Methods

	// RVA: 0x4DB8014 Offset: 0x4DB8014 VA: 0x4DB8014 Slot: 6
	public override uint GetModelType() { }

	// RVA: 0x4DB8074 Offset: 0x4DB8074 VA: 0x4DB8074
	public bool LoadProject(byte[] projectDataBytes, OJPNCONCAAP version) { }

	// RVA: 0x4DB86F0 Offset: 0x4DB86F0 VA: 0x4DB86F0
	public bool Export(out byte[] editorDataBytes, ref EditorMiscData miscData) { }

	// RVA: 0x4DB87A8 Offset: 0x4DB87A8 VA: 0x4DB87A8
	private void CollectAllRefSceneEntity(EditorMiscData miscData) { }

	// RVA: 0x4DB8DAC Offset: 0x4DB8DAC VA: 0x4DB8DAC
	public bool UnloadProject() { }

	// RVA: 0x4DB81EC Offset: 0x4DB81EC VA: 0x4DB81EC
	private void LoadConfig() { }

	// RVA: 0x4DAFE6C Offset: 0x4DAFE6C VA: 0x4DAFE6C
	public int GetEditorAssetDataCount() { }

	// RVA: 0x4DAFF04 Offset: 0x4DAFF04 VA: 0x4DAFF04
	public AEDLBHLOOGD GetEditorAssetData(int index) { }

	// RVA: 0x4DB8BDC Offset: 0x4DB8BDC VA: 0x4DB8BDC
	public CGIAJEFBIAM GetTimelineData(AEDLBHLOOGD editorAssetData) { }

	// RVA: 0x4DB8E98 Offset: 0x4DB8E98 VA: 0x4DB8E98
	public AEDLBHLOOGD CreateNewPerformance() { }

	// RVA: 0x4DB93B0 Offset: 0x4DB93B0 VA: 0x4DB93B0
	private string GetNewPerformanceName() { }

	// RVA: 0x4DB95C4 Offset: 0x4DB95C4 VA: 0x4DB95C4
	private string GetNewCopyPerformanceName(string originName) { }

	// RVA: 0x4DB97DC Offset: 0x4DB97DC VA: 0x4DB97DC
	public bool CopyPerformance(int index) { }

	// RVA: 0x4DB9C9C Offset: 0x4DB9C9C VA: 0x4DB9C9C
	public void RemovePerformance(int index) { }

	// RVA: 0x4DB9F30 Offset: 0x4DB9F30 VA: 0x4DB9F30
	public bool UpdataSave(AEDLBHLOOGD editorAssetData) { }

	// RVA: 0x4DBA110 Offset: 0x4DBA110 VA: 0x4DBA110
	public bool Rename(int index, string newPerformanceName) { }

	// RVA: 0x4DBA4FC Offset: 0x4DBA4FC VA: 0x4DBA4FC
	public uint GetAssetCount() { }

	// RVA: 0x4DBA59C Offset: 0x4DBA59C VA: 0x4DBA59C
	public void GetTimelineLogInfo(ref uint timeline_asset_cnt, ref List<EventLogger.EventTypeWorkshopSceneEdit.TimelineTrackInfo> timeline_track_info, ref uint timeline_track_edit_time, ref uint timeline_scene_edit_time, ref uint timeline_asset_avg_duration, ref List<uint> timeline_switch_camera_track_cnt, ref uint timeline_camera_track_fpv_edit_time, ref uint timeline_camera_track_normal_edit_time, ref List<EventLogger.EventTypeWorkshopSceneEdit.TimelineAnimationTrackInfo> timeline_animation_track_info, ref List<EventLogger.EventTypeWorkshopSceneEdit.TimelineAudioTrackInfo> timeline_audio_track_info, ref uint timeline_event_track_send_cnt, ref uint timeline_audience_pers_btn_cnt) { }

	// RVA: 0x4DBB330 Offset: 0x4DBB330 VA: 0x4DBB330
	private void CollectTimelineDataInfo(CGIAJEFBIAM timelineData, ref List<uint> timeline_switch_camera_track_cnt, ref Dictionary<string, uint> timeline_animation_track_map, ref Dictionary<string, uint> timeline_audio_track_map, ref uint timeline_event_track_send_cnt) { }

	// RVA: 0x4DBB70C Offset: 0x4DBB70C VA: 0x4DBB70C
	private void CollectTimelineTrackInfo(FKJIPCNKEHP trackData, ref uint timeline_switch_camera_track_cnt, ref Dictionary<string, uint> timeline_animation_track_map, ref Dictionary<string, uint> timeline_audio_track_map, ref uint timeline_event_track_send_cnt) { }

	// RVA: 0x4DBB978 Offset: 0x4DBB978 VA: 0x4DBB978
	private void CollectTimelineAudioTrackInfo(FKJIPCNKEHP track, ref Dictionary<string, uint> timeline_audio_track_map) { }

	// RVA: 0x4DBBFD8 Offset: 0x4DBBFD8 VA: 0x4DBBFD8
	private void CollectTimelineEventTrackInfo(FKJIPCNKEHP track, ref uint timeline_event_track_send_cnt) { }

	// RVA: 0x4DBBCA8 Offset: 0x4DBBCA8 VA: 0x4DBBCA8
	private void CollectTimelineAnimationTrackInfo(FKJIPCNKEHP track, ref Dictionary<string, uint> timeline_animation_track_map) { }

	// RVA: 0x4DBB580 Offset: 0x4DBB580 VA: 0x4DBB580
	private string GetTrackName(int trackType) { }

	// RVA: 0x4DBC214 Offset: 0x4DBC214 VA: 0x4DBC214
	public void EnterTrackEditView() { }

	// RVA: 0x4DBC2CC Offset: 0x4DBC2CC VA: 0x4DBC2CC
	public void ExitTrackEditView(uint pauseTime) { }

	// RVA: 0x4DBC3E0 Offset: 0x4DBC3E0 VA: 0x4DBC3E0
	public void EnterSceneEditView() { }

	// RVA: 0x4DBC498 Offset: 0x4DBC498 VA: 0x4DBC498
	public void ExitSceneEditView(uint pauseTime) { }

	// RVA: 0x4DBC5AC Offset: 0x4DBC5AC VA: 0x4DBC5AC
	public void EnterCameraTrackFpvEditView() { }

	// RVA: 0x4DBC678 Offset: 0x4DBC678 VA: 0x4DBC678
	public void ExitCameraTrackFpvEditView(uint pauseTime) { }

	// RVA: 0x4DBC770 Offset: 0x4DBC770 VA: 0x4DBC770
	public void EnterCameraTrackNormalEditView() { }

	// RVA: 0x4DBC83C Offset: 0x4DBC83C VA: 0x4DBC83C
	public void ExitCameraTrackNormalEditView(uint pauseTime) { }

	// RVA: 0x4DBC934 Offset: 0x4DBC934 VA: 0x4DBC934
	public void CollectTimelineAudiencePersCount() { }

	// RVA: 0x4DBC99C Offset: 0x4DBC99C VA: 0x4DBC99C
	public List<UGCTimelineEditRule> GetTimelineRuleTips() { }

	// RVA: 0x4DBCA60 Offset: 0x4DBCA60 VA: 0x4DBCA60
	public bool CheckShowInInspector(int propID) { }

	// RVA: 0x4DBCB08 Offset: 0x4DBCB08 VA: 0x4DBCB08
	public List<UGCTimelineEditTracksConfig> GetParentTracks() { }

	// RVA: 0x4DBCDF0 Offset: 0x4DBCDF0 VA: 0x4DBCDF0
	public UGCTimelineEditTracksConfig GetTrackConfig(GAEAOKPPCHL trackType) { }

	// RVA: 0x4DBCEB4 Offset: 0x4DBCEB4 VA: 0x4DBCEB4
	public bool TryGetBindTrackByTypeName(string typeName, out UGCTimelineEditTracksConfig cfg) { }

	// RVA: 0x4DBD108 Offset: 0x4DBD108 VA: 0x4DBD108
	public void .ctor() { }
}
