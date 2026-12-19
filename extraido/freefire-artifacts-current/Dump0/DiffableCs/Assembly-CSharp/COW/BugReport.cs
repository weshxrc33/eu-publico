// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class BugReport // TypeDefIndex: 32066
{

	// Fields
	[CompilerGenerated]
	private static bool <IsInited>k__BackingField; // 0x0
	private static List<BugReport.IBugReporter> _Impls; // 0x8

	// Properties
	public static bool Enabled { get; }
	public static bool IsInited { get; set; }

	// Methods

	// RVA: 0x54CAD44 Offset: 0x54CAD44 VA: 0x54CAD44
	public static bool get_Enabled() { }

	[CompilerGenerated]
	// RVA: 0x54CAD88 Offset: 0x54CAD88 VA: 0x54CAD88
	public static bool get_IsInited() { }

	[CompilerGenerated]
	// RVA: 0x54CAE04 Offset: 0x54CAE04 VA: 0x54CAE04
	private static void set_IsInited(bool value) { }

	// RVA: 0x54CAE90 Offset: 0x54CAE90 VA: 0x54CAE90
	public static void Init() { }

	// RVA: 0x54CB3E0 Offset: 0x54CB3E0 VA: 0x54CB3E0
	public static void SetUnityLogTypes(int logTypes) { }

	// RVA: 0x54CB618 Offset: 0x54CB618 VA: 0x54CB618
	public static void OverrideUnityLogTypes(int logTypes) { }

	// RVA: 0x54CB858 Offset: 0x54CB858 VA: 0x54CB858
	public static void SetUserId(string userId) { }

	// RVA: 0x54CBA90 Offset: 0x54CBA90 VA: 0x54CBA90
	public static void SetKeyValue(string key, string value, string time = "") { }

	// RVA: 0x54CC17C Offset: 0x54CC17C VA: 0x54CC17C
	public static void Log(string msg) { }

	[IDTag(0)]
	// RVA: 0x54CC3B4 Offset: 0x54CC3B4 VA: 0x54CC3B4
	public static void Report(string source, string msg, string stacktrace) { }

	[IDTag(1)]
	// RVA: 0x54CC610 Offset: 0x54CC610 VA: 0x54CC610
	public static void Report(Exception exception) { }

	// RVA: 0x54CC850 Offset: 0x54CC850 VA: 0x54CC850
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private interface IBugReporter // TypeDefIndex: 32064
{

	// Properties
	public abstract bool IsInited { get; }

	// Methods

	//  Slot: 0
	public abstract bool get_IsInited();

	//  Slot: 1
	public abstract void Init();

	//  Slot: 2
	public abstract void SetUnityLogTypes(int logTypes);

	//  Slot: 3
	public abstract void OverrideUnityLogTypes(int logTypes);

	//  Slot: 4
	public abstract void SetUserId(string userId);

	//  Slot: 5
	public abstract void SetKeyValue(string key, string value);

	//  Slot: 6
	public abstract void Record(string msg);

	//  Slot: 7
	public abstract void Report(string src, string msg, string stacktrace);

	//  Slot: 8
	public abstract void Report(Exception exception);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Crashlytics : BugReport.IBugReporter // TypeDefIndex: 32065
{

	// Fields
	private int _ReportCount; // 0x10
	private int UnityLogTypes; // 0x14
	private int OverrideLogTypes; // 0x18

	// Properties
	public static bool Enabled { get; }
	public bool IsInited { get; }

	// Methods

	// RVA: 0x54CB2F8 Offset: 0x54CB2F8 VA: 0x54CB2F8
	public static bool get_Enabled() { }

	// RVA: 0x54CC8E4 Offset: 0x54CC8E4 VA: 0x54CC8E4 Slot: 4
	public bool get_IsInited() { }

	// RVA: 0x54CC9E0 Offset: 0x54CC9E0 VA: 0x54CC9E0 Slot: 5
	public void Init() { }

	// RVA: 0x54CCC6C Offset: 0x54CCC6C VA: 0x54CCC6C
	private void OnApplicationLogMessageReceived(string logString, string stacktrace, LogType type) { }

	// RVA: 0x54CCC04 Offset: 0x54CCC04 VA: 0x54CCC04 Slot: 6
	public void SetUnityLogTypes(int logTypes) { }

	// RVA: 0x54CCF6C Offset: 0x54CCF6C VA: 0x54CCF6C Slot: 7
	public void OverrideUnityLogTypes(int logTypes) { }

	// RVA: 0x54CCFD4 Offset: 0x54CCFD4 VA: 0x54CCFD4 Slot: 8
	public void SetUserId(string userId) { }

	// RVA: 0x54CD09C Offset: 0x54CD09C VA: 0x54CD09C Slot: 9
	public void SetKeyValue(string key, string value) { }

	// RVA: 0x54CCDE0 Offset: 0x54CCDE0 VA: 0x54CCDE0 Slot: 10
	public void Record(string msg) { }

	[IDTag(0)]
	// RVA: 0x54CD158 Offset: 0x54CD158 VA: 0x54CD158 Slot: 11
	public void Report(string src, string msg, string stacktrace) { }

	[IDTag(1)]
	// RVA: 0x54CD33C Offset: 0x54CD33C VA: 0x54CD33C Slot: 12
	public void Report(Exception exception) { }

	// RVA: 0x54CB390 Offset: 0x54CB390 VA: 0x54CB390
	public void .ctor() { }

	[CompilerGenerated]
	// RVA: 0x54CD4CC Offset: 0x54CD4CC VA: 0x54CD4CC
	private void <Init>b__5_0() { }
}
