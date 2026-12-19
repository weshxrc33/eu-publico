// Dll : Assembly-CSharp.dll
// Namespace: UMA
public class SharedUMAHelper // TypeDefIndex: 1096
{

	// Fields
	public static Dictionary<uint, SharedUMAHelper.UMASharedData> sharedData; // 0x0

	// Methods

	// RVA: 0x18BB0C4 Offset: 0x18BB0C4 VA: 0x18BB0C4
	public static bool SharedTexExist(UMAData umaData) { }

	// RVA: 0x18BB1A0 Offset: 0x18BB1A0 VA: 0x18BB1A0
	public static void SaveSharedTex(UMAData umaData) { }

	// RVA: 0x18BB558 Offset: 0x18BB558 VA: 0x18BB558
	public static bool SharedMeshExist(UMAData umaData) { }

	// RVA: 0x18BB678 Offset: 0x18BB678 VA: 0x18BB678
	public static void SaveSharedMesh(UMAData umaData) { }

	// RVA: 0x18BB844 Offset: 0x18BB844 VA: 0x18BB844
	public static void ReleaseSharedData() { }

	// RVA: 0x18BBCFC Offset: 0x18BBCFC VA: 0x18BBCFC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class UMASharedData // TypeDefIndex: 1095
{

	// Fields
	public List<Texture[]> sharedResultingTextures; // 0x10
	public Mesh sharedMesh; // 0x18

	// Methods

	// RVA: 0x18BB550 Offset: 0x18BB550 VA: 0x18BB550
	public void .ctor() { }
}
