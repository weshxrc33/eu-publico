// Dll : Assembly-CSharp.dll
// Namespace: 
public class SceneStreamerInfoHelper // TypeDefIndex: 708
{

	// Fields
	private static SceneStreamerInfoHelper m_Instance; // 0x0
	public bool m_HaveUnloaded; // 0x10
	public bool EnableMeshUnload; // 0x11
	public bool EnableTextureUnload; // 0x12
	private bool m_IsInited; // 0x13
	private Dictionary<uint, StreamerMeshInfo> m_MeshInfos; // 0x18
	private Dictionary<uint, StreamerTextureInfo> m_TexureInfos; // 0x20
	private List<StreamerObjectRefInfo> m_NeedUnloadInfos; // 0x28

	// Properties
	public static SceneStreamerInfoHelper Instance { get; }

	// Methods

	// RVA: 0x62BB1A8 Offset: 0x62BB1A8 VA: 0x62BB1A8
	public static SceneStreamerInfoHelper get_Instance() { }

	// RVA: 0x62BBEB8 Offset: 0x62BBEB8 VA: 0x62BBEB8
	public static SceneStreamerInfoHelper CreateInstance(bool enable_mesh_unload, bool enbale_texture_unlaod) { }

	// RVA: 0x62BC0E4 Offset: 0x62BC0E4 VA: 0x62BC0E4
	public static void ClearInstance() { }

	// RVA: 0x62BBF98 Offset: 0x62BBF98 VA: 0x62BBF98
	public void Init(bool enable_mesh_unload, bool enbale_texture_unlaod) { }

	// RVA: 0x62BC14C Offset: 0x62BC14C VA: 0x62BC14C
	public void UnInit() { }

	// RVA: 0x62BC23C Offset: 0x62BC23C VA: 0x62BC23C
	public void UpdateObjectRefs(StreamerSceneCollectionInfo scene_streamer_info) { }

	// RVA: 0x62BB214 Offset: 0x62BB214 VA: 0x62BB214
	public StreamerMeshInfo FindMeshInfo(uint _mesh_id, bool could_create = false) { }

	// RVA: 0x62BB320 Offset: 0x62BB320 VA: 0x62BB320
	public StreamerTextureInfo FindTextureInfo(uint _text_id, bool could_create = false) { }

	// RVA: 0x62BBC10 Offset: 0x62BBC10 VA: 0x62BBC10
	public void RemoveMeshInfo(uint _mesh_id) { }

	// RVA: 0x62BBD9C Offset: 0x62BBD9C VA: 0x62BBD9C
	public void RemoveTexureInfo(uint _texture_id) { }

	// RVA: 0x62BBA1C Offset: 0x62BBA1C VA: 0x62BBA1C
	public void RecordNeedUnloadObject(StreamerObjectRefInfo ref_info) { }

	// RVA: 0x62BC498 Offset: 0x62BC498 VA: 0x62BC498
	public void UnloadUnusedAssets() { }

	// RVA: 0x62BBF88 Offset: 0x62BBF88 VA: 0x62BBF88
	public void .ctor() { }
}
