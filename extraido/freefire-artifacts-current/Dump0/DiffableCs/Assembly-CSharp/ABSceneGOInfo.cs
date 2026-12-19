// Dll : Assembly-CSharp.dll
// Namespace: 
public class ABSceneGOInfo // TypeDefIndex: 710
{

	// Fields
	public int m_id; // 0x10
	public int m_prefabID; // 0x14
	public Vector3 m_pos; // 0x18
	public Quaternion m_rotation; // 0x24
	public Vector3 m_scale; // 0x34
	public string m_previewName; // 0x40
	public List<ABSceneLightMapInfo> m_lightmapInfoList; // 0x48
	public ABLevelObjectInfo LevelObjectInfo; // 0x50
	public List<AlterationInfo> m_alterations; // 0x58
	public const float PositionTolerance = 0.0001;
	public const float ScaleTolerance = 0.0001;

	// Methods

	// RVA: 0x62BC788 Offset: 0x62BC788 VA: 0x62BC788
	public void .ctor(int id, int prefabid, Vector3 pos, Quaternion rotation, Vector3 scale, string previewname, List<ABSceneLightMapInfo> lightmapInfoList) { }

	// RVA: 0x62BC850 Offset: 0x62BC850 VA: 0x62BC850
	public void .ctor(int prefabid, Vector3 pos, Quaternion rotation, Vector3 scale, string previewname, List<ABSceneLightMapInfo> lightmapInfoList) { }

	// RVA: 0x62BC90C Offset: 0x62BC90C VA: 0x62BC90C
	public static bool IsPositionClose(Vector3 a, Vector3 b) { }

	// RVA: 0x62BC958 Offset: 0x62BC958 VA: 0x62BC958
	public static bool IsScaleClose(float a, float b) { }

	// RVA: 0x62BC97C Offset: 0x62BC97C VA: 0x62BC97C
	public static bool IsSame(ABSceneGOInfo a, ABSceneGOInfo b) { }

	// RVA: 0x62BC9C4 Offset: 0x62BC9C4 VA: 0x62BC9C4
	public static bool IsSameExceptID(ABSceneGOInfo a, ABSceneGOInfo b) { }
}
