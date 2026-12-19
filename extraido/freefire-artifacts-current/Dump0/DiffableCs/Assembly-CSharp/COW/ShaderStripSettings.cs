// Dll : Assembly-CSharp.dll
// Namespace: COW
[CreateAssetMenu(fileName = "ShaderStripSettings", menuName = "ShaderStripSettings")]
public class ShaderStripSettings : ScriptableObject // TypeDefIndex: 12847
{

	// Fields
	private const string EngineFileName = "ShaderStripSettings";
	private const int MAX_DATA_ID = 254;
	private const int MAX_AB_PATH_KEYWORD_LENGTH = 256;
	public ShaderStripSettings.KeywordStripInfo[] KeywordStripInfos; // 0x18
	public ShaderStripSettings.ShaderLoadPathInfo[] ShaderLoadPathInfos; // 0x20
	private static ShaderStripSettings m_Instance; // 0x0
	private int m_CurActiveDataID; // 0x28

	// Properties
	public static ShaderStripSettings instance { get; }
	public static bool EnableShaderKeywordStripByConfig { get; }

	// Methods

	// RVA: 0x598D340 Offset: 0x598D340 VA: 0x598D340
	public static ShaderStripSettings get_instance() { }

	// RVA: 0x598D508 Offset: 0x598D508 VA: 0x598D508
	public static bool get_EnableShaderKeywordStripByConfig() { }

	// RVA: 0x598D5EC Offset: 0x598D5EC VA: 0x598D5EC
	public static bool HaveEnoughStorage(long bytes) { }

	// RVA: 0x598D68C Offset: 0x598D68C VA: 0x598D68C
	public void SaveToEngineFile() { }

	// RVA: 0x598E0A4 Offset: 0x598E0A4 VA: 0x598E0A4
	private static void WriteKeywordsToDatas(List<string> keywords, ref List<byte> datas) { }

	// RVA: 0x598E238 Offset: 0x598E238 VA: 0x598E238
	public void AppyStripSettings() { }

	// RVA: 0x598E34C Offset: 0x598E34C VA: 0x598E34C
	public void ApplyStripByDataID(int data_id) { }

	// RVA: 0x598E420 Offset: 0x598E420 VA: 0x598E420
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class KeywordStripInfo // TypeDefIndex: 12844
{

	// Fields
	public int DataID; // 0x10
	public List<string> ValidKeywords; // 0x18
	public List<string> StripKeywords; // 0x20

	// Methods

	// RVA: 0x598E430 Offset: 0x598E430 VA: 0x598E430
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EShaderLoadPathType // TypeDefIndex: 12845
{

	// Fields
	public int value__; // 0x0
	public const ShaderStripSettings.EShaderLoadPathType kLoadPathAuto = 0;
	public const ShaderStripSettings.EShaderLoadPathType kLoadPathFromApk = 1;
	public const ShaderStripSettings.EShaderLoadPathType kLoadPathFromTargetAB = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
public class ShaderLoadPathInfo // TypeDefIndex: 12846
{

	// Fields
	public string ShaderName; // 0x10
	public ShaderStripSettings.EShaderLoadPathType LoadType; // 0x18
	public string ABName; // 0x20

	// Methods

	// RVA: 0x598E4E0 Offset: 0x598E4E0 VA: 0x598E4E0
	public void .ctor() { }
}
