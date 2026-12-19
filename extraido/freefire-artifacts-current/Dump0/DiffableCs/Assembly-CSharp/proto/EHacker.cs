// Dll : Assembly-CSharp.dll
// Namespace: proto
[ProtoContract]
public class EHacker // TypeDefIndex: 6969
{

	// Methods

	// RVA: 0x3A8977C Offset: 0x3A8977C VA: 0x3A8977C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum HackerPoolCdt // TypeDefIndex: 6966
{

	// Fields
	public int value__; // 0x0
	public const EHacker.HackerPoolCdt HackerPoolCdt_NONE = 0;
	public const EHacker.HackerPoolCdt HackerPoolCdt_SIGNATURE_LOGIN = 1;
	public const EHacker.HackerPoolCdt HackerPoolCdt_FFANTI = 2;
	public const EHacker.HackerPoolCdt HackerPoolCdt_START_TIME = 3;
	public const EHacker.HackerPoolCdt HackerPoolCdt_MD5_FILE_EXCEPTION = 4;
	public const EHacker.HackerPoolCdt HackerPoolCdt_MD5_SCAN_COUNT = 5;
	public const EHacker.HackerPoolCdt HackerPoolCdt_MD5_COUNT = 6;
	public const EHacker.HackerPoolCdt HackerPoolCdt_PMS_HOOK = 7;
	public const EHacker.HackerPoolCdt HackerPoolCdt_CLIENT_INFO_EMPTY = 8;
	public const EHacker.HackerPoolCdt HackerPoolCdt_NATIVE_RESULT = 9;
	public const EHacker.HackerPoolCdt HackerPoolCdt_MD5_COUNT_AND_VALUE = 15;
	public const EHacker.HackerPoolCdt HackerPoolCdt_MATCH_MODE_CHECK = 16;
	public const EHacker.HackerPoolCdt HackerPoolCdt_IS_HACKER_CHECK = 17;
	public const EHacker.HackerPoolCdt HackerPoolCdt_GIN_CHECK_DATA_EMPTY_ANDROID = 18;
	public const EHacker.HackerPoolCdt HackerPoolCdt_GIN_CHECK_DATA_EMPTY_IOS = 19;
	public const EHacker.HackerPoolCdt HackerPoolCdt_GIN_CHECK_DATA_EMPTY_PC = 20;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum HackerCdtManner // TypeDefIndex: 6967
{

	// Fields
	public int value__; // 0x0
	public const EHacker.HackerCdtManner HackerCdtManner_EQU = 0;
	public const EHacker.HackerCdtManner HackerCdtManner_CVR = 1;
	public const EHacker.HackerCdtManner HackerCdtManner_GTR = 2;
	public const EHacker.HackerCdtManner HackerCdtManner_LSS = 3;
	public const EHacker.HackerCdtManner HackerCdtManner_JSON_EQU = 4;
	public const EHacker.HackerCdtManner HackerCdtManner_JSON_NOT_EQU = 5;
	public const EHacker.HackerCdtManner HackerCdtManner_EQU_OPPOSITE = 6;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[ProtoContract]
public enum HackerCdtID // TypeDefIndex: 6968
{

	// Fields
	public int value__; // 0x0
	public const EHacker.HackerCdtID HackerCdtID_NONE = 0;
	public const EHacker.HackerCdtID HackerCdtID_FALSIFY_MEM_VALUE = 100;
	public const EHacker.HackerCdtID HackerCdtID_CLIENT_INFO_EMPTY = 101;
}
