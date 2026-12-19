// Dll : Assembly-CSharp-firstpass.dll
// Namespace: Spine.Unity
public static class SkeletonDataCompatibility // TypeDefIndex: 41944
{
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
public enum SourceType // TypeDefIndex: 41941
{

	// Fields
	public int value__; // 0x0
	public const SkeletonDataCompatibility.SourceType Json = 0;
	public const SkeletonDataCompatibility.SourceType Binary = 1;
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class VersionInfo // TypeDefIndex: 41942
{

	// Fields
	public string rawVersion; // 0x10
	public int[] version; // 0x18
	public SkeletonDataCompatibility.SourceType sourceType; // 0x20

	// Methods

	// RVA: 0x143DA20 Offset: 0x143DA20 VA: 0x143DA20
	public void .ctor() { }
}

// Dll : Assembly-CSharp-firstpass.dll
// Namespace: 
[Serializable]
public class CompatibilityProblemInfo // TypeDefIndex: 41943
{

	// Fields
	public SkeletonDataCompatibility.VersionInfo actualVersion; // 0x10
	public int[][] compatibleVersions; // 0x18
	public string explicitProblemDescription; // 0x20

	// Methods

	// RVA: 0x143DA28 Offset: 0x143DA28 VA: 0x143DA28
	public string DescriptionString() { }

	// RVA: 0x143DD40 Offset: 0x143DD40 VA: 0x143DD40
	public void .ctor() { }
}
