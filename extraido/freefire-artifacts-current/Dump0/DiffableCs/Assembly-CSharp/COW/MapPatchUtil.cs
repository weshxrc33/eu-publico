// Dll : Assembly-CSharp.dll
// Namespace: COW
public class MapPatchUtil // TypeDefIndex: 14396
{

	// Fields
	public const int PatchBaseIndexGap = 10000000;
	public const int SubPatchBaseIndexGap = 100000;
	public const string MapPatchConfigName = "mappatchconfig.csv";
	private const string m_MapPatchConfigABName = "mappatchconfig_";

	// Methods

	// RVA: 0x15CD6F0 Offset: 0x15CD6F0 VA: 0x15CD6F0
	public static string GetMapPatchConfigABName(ResDownloadType downloadType) { }

	// RVA: 0x15CD7C4 Offset: 0x15CD7C4 VA: 0x15CD7C4
	public static StreamPrefabSource StreamPrefabIdToIndex(int prefabID, out int patchIndex, out int abPathIndex) { }

	// RVA: 0x15CDA38 Offset: 0x15CDA38 VA: 0x15CDA38
	public static int GetPatchBaseID(StreamPrefabSource patchType, int patchIndex) { }

	// RVA: 0x15CDAB0 Offset: 0x15CDAB0 VA: 0x15CDAB0
	public static List<CSVBaseData> LoadMapPatchDefCSV(string mapPatchConfigABName) { }

	// RVA: 0x15CDDBC Offset: 0x15CDDBC VA: 0x15CDDBC
	public static Transform FindNodesRecursive(Transform parent, string[] pathSegments, int index, Vector3 targetPos) { }

	// RVA: 0x15CB830 Offset: 0x15CB830 VA: 0x15CB830
	public static string ReadString(BinaryReader binReader) { }

	// RVA: 0x15CB8EC Offset: 0x15CB8EC VA: 0x15CB8EC
	public static List<ABSceneGOInfo> ReadListABSceneGOInfo(BinaryReader binReader, int formatVersion, bool needAlter = false) { }

	// RVA: 0x15CC494 Offset: 0x15CC494 VA: 0x15CC494
	public static List<int> ReadListInt(BinaryReader binReader) { }

	// RVA: 0x15CADB0 Offset: 0x15CADB0 VA: 0x15CADB0
	public static List<string> ReadListString(BinaryReader binReader) { }

	// RVA: 0x15CAA38 Offset: 0x15CAA38 VA: 0x15CAA38
	public static List<NonstreamData> ReadListNonstreamData(BinaryReader binReader) { }

	// RVA: 0x15CA558 Offset: 0x15CA558 VA: 0x15CA558
	public static List<NotInStreamerData> ReadListNotInStreamerData(BinaryReader binReader) { }

	// RVA: 0x15CA268 Offset: 0x15CA268 VA: 0x15CA268
	public static NotInStreamerLightmaps ReadNotInStreamerLightmaps(BinaryReader binReader) { }

	// RVA: 0x15CE274 Offset: 0x15CE274 VA: 0x15CE274
	public void .ctor() { }
}
