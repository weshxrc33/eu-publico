// Dll : Assembly-CSharp.dll
// Namespace: COW
public class FFRecordRealtime // TypeDefIndex: 13493
{

	// Fields
	private static Dictionary<byte, FFRecordRealtime.RecordRealtime> m_RecordRealtimeDict; // 0x0

	// Methods

	// RVA: 0x5A8429C Offset: 0x5A8429C VA: 0x5A8429C
	public static void RecordApplicationPauseTime(bool paused) { }

	// RVA: 0x5A848C4 Offset: 0x5A848C4 VA: 0x5A848C4
	public static void StartRecordTime(FFRecordRealtime.ERecordType type, bool reStart = true) { }

	// RVA: 0x5A84B50 Offset: 0x5A84B50 VA: 0x5A84B50
	public static float EndRecordTime(FFRecordRealtime.ERecordType type) { }

	// RVA: 0x5A85008 Offset: 0x5A85008 VA: 0x5A85008
	public static float GetRecordTime(FFRecordRealtime.ERecordType type) { }

	// RVA: 0x5A847DC Offset: 0x5A847DC VA: 0x5A847DC
	private static bool CheckIsValid() { }

	// RVA: 0x5A85444 Offset: 0x5A85444 VA: 0x5A85444
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum ERecordType // TypeDefIndex: 13491
{

	// Fields
	public byte value__; // 0x0
	public const FFRecordRealtime.ERecordType None = 0;
	public const FFRecordRealtime.ERecordType LauncherLoadingTime = 1;
	public const FFRecordRealtime.ERecordType SdkLoginTime = 2;
	public const FFRecordRealtime.ERecordType ServerLoginTime = 3;
	public const FFRecordRealtime.ERecordType RetrieveVersionTime = 4;
	public const FFRecordRealtime.ERecordType HotUpdateDownloadTime = 5;
	public const FFRecordRealtime.ERecordType LeaveGameLoadingTime = 6;
	public const FFRecordRealtime.ERecordType EnterWaitingIslandLoadingTime = 7;
	public const FFRecordRealtime.ERecordType EnterGameLoadingTime = 8;
	public const FFRecordRealtime.ERecordType EnterGameFakeLoadingTime = 9;
	public const FFRecordRealtime.ERecordType LeaveGameGlobalFps2Time = 10;
	public const FFRecordRealtime.ERecordType LauncherHotUpdateTime = 11;
	public const FFRecordRealtime.ERecordType LauncherOptionalDownloadTime = 12;
	public const FFRecordRealtime.ERecordType LauncherMultiRegionDownloadTime = 13;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RecordRealtime // TypeDefIndex: 13492
{

	// Fields
	public FFRecordRealtime.ERecordType type; // 0x10
	public float timestamp; // 0x14
	public float times; // 0x18
	public byte flag; // 0x1C

	// Methods

	// RVA: 0x5A84B48 Offset: 0x5A84B48 VA: 0x5A84B48
	public void .ctor() { }
}
