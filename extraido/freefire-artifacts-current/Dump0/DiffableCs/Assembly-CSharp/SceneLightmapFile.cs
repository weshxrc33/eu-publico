// Dll : Assembly-CSharp.dll
// Namespace: 
public class SceneLightmapFile : ScriptableObject // TypeDefIndex: 837
{

	// Fields
	public int versionID; // 0x18
	public bool version2018; // 0x1C
	public List<LightmapAreaInfoNoRef> areaLightmaps; // 0x20

	// Methods

	// RVA: 0x6FC416C Offset: 0x6FC416C VA: 0x6FC416C
	public static bool SameID(int[] lhs, int[] rhs, int offset = 0) { }

	// RVA: 0x6FC42BC Offset: 0x6FC42BC VA: 0x6FC42BC
	public LightmapAreaInfoNoRef GetAreaLightmap(int[] areaID, bool createIfNotExists = true) { }

	// RVA: 0x6FC4498 Offset: 0x6FC4498 VA: 0x6FC4498
	public void .ctor() { }
}
