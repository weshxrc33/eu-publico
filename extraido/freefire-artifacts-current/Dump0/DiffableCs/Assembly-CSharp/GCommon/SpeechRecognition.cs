// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class SpeechRecognition // TypeDefIndex: 38985
{

	// Fields
	private static Action<string, string[]> _Log; // 0x0
	private static Action<string, string[]> _LogError; // 0x8
	private static List<SpeechRecognition.ISpeechRecognitionObserver> _Observers; // 0x10
	private static SpeechRecognition.Impl _I; // 0x18

	// Properties
	public static SpeechRecognition.Impl I { get; }

	// Methods

	// RVA: 0x71A75E8 Offset: 0x71A75E8 VA: 0x71A75E8
	public static void SetLog(Action<string, string[]> log) { }

	// RVA: 0x71A7654 Offset: 0x71A7654 VA: 0x71A7654
	public static void SetLogError(Action<string, string[]> log) { }

	// RVA: 0x71A76C0 Offset: 0x71A76C0 VA: 0x71A76C0
	protected static void Log(string format, string[] parameters) { }

	// RVA: 0x71A79EC Offset: 0x71A79EC VA: 0x71A79EC
	protected static void LogError(string format, string[] parameters) { }

	// RVA: 0x71A7AF8 Offset: 0x71A7AF8 VA: 0x71A7AF8
	public static void Register(SpeechRecognition.ISpeechRecognitionObserver observer) { }

	// RVA: 0x71A7C34 Offset: 0x71A7C34 VA: 0x71A7C34
	public static void Unregister(SpeechRecognition.ISpeechRecognitionObserver observer) { }

	// RVA: 0x71A7D0C Offset: 0x71A7D0C VA: 0x71A7D0C
	private static void _NotifyObservers_OnAuthorizationResponse(Nullable<bool> result) { }

	// RVA: 0x71A7E7C Offset: 0x71A7E7C VA: 0x71A7E7C
	private static void _NotifyObservers_OnGetAvailableLanguages(string error, SpeechRecognition.LanguageStatus languageStatus) { }

	// RVA: 0x71A8000 Offset: 0x71A8000 VA: 0x71A8000
	private static void _NotifyObservers_RecordedAndRecognized(bool isFinal, string[] matches) { }

	// RVA: 0x71A8178 Offset: 0x71A8178 VA: 0x71A8178
	private static void _NotifyObservers_DictationBreak() { }

	// RVA: 0x71A82E4 Offset: 0x71A82E4 VA: 0x71A82E4
	private static void _NotifyObservers_OnReadyToRecordAndRecognize() { }

	// RVA: 0x71A8450 Offset: 0x71A8450 VA: 0x71A8450
	private static void _NotifyObservers_OnError(string error, bool shouldForceStop) { }

	// RVA: 0x71A7818 Offset: 0x71A7818 VA: 0x71A7818
	public static SpeechRecognition.Impl get_I() { }

	// RVA: 0x71A85D4 Offset: 0x71A85D4 VA: 0x71A85D4
	public void .ctor() { }

	// RVA: 0x71A85DC Offset: 0x71A85DC VA: 0x71A85DC
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface ISpeechRecognitionObserver // TypeDefIndex: 38977
{

	// Methods

	//  Slot: 0
	public abstract void OnAuthorizationResponse(Nullable<bool> result);

	//  Slot: 1
	public abstract void OnRecordedAndRecognizedText(bool isFinal, string[] matches);

	//  Slot: 2
	public abstract void OnReadyToRecordAndRecognize();

	//  Slot: 3
	public abstract void OnDictationBreak();

	//  Slot: 4
	public abstract void OnError(string error, bool shouldForceStop);

	//  Slot: 5
	public abstract void OnGetAvailableLanguages(string error, SpeechRecognition.LanguageStatus languageStatus);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LanguageStatus // TypeDefIndex: 38978
{

	// Fields
	public string[] Availables; // 0x10
	public string[] Availables_Online; // 0x18
	public string[] Availables_Installed; // 0x20
	public string[] Unavailables_Installable; // 0x28
	public string[] Unavailables_Installing; // 0x30

	// Methods

	// RVA: 0x71A8670 Offset: 0x71A8670 VA: 0x71A8670
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class Impl : MonoBehaviour // TypeDefIndex: 38979
{

	// Fields
	[CompilerGenerated]
	private bool <DictationMode>k__BackingField; // 0x20
	[CompilerGenerated]
	private bool <PreferOffline>k__BackingField; // 0x21
	[CompilerGenerated]
	private bool <EnforceOnDevice>k__BackingField; // 0x22
	[CompilerGenerated]
	private bool <ReportPartialResults>k__BackingField; // 0x23
	[CompilerGenerated]
	private bool <Debug>k__BackingField; // 0x24

	// Properties
	public virtual bool ShouldWaitForReady { get; }
	public virtual bool AutoRestart { get; set; }
	public virtual bool MaximizeStandby { get; set; }
	public virtual bool CanChangeDictationMode { get; }
	public virtual bool DictationMode { get; set; }
	public virtual bool CanChangePreferOffline { get; }
	public virtual bool PreferOffline { get; set; }
	public virtual bool CanEnforceOnDevice { get; }
	public virtual bool EnforceOnDevice { get; set; }
	public virtual bool ReportPartialResults { get; set; }
	public virtual bool Debug { get; set; }
	public virtual bool CanInstallLanguages { get; }
	public virtual bool WillReportDuringLanguageInstalls { get; }

	// Methods

	// RVA: 0x71A8678 Offset: 0x71A8678 VA: 0x71A8678
	private void Awake() { }

	// RVA: 0x71A86CC Offset: 0x71A86CC VA: 0x71A86CC
	private void Start() { }

	// RVA: 0x71A86D0 Offset: 0x71A86D0 VA: 0x71A86D0 Slot: 4
	public virtual bool SupportRecordAndRecognize() { }

	// RVA: 0x71A86D8 Offset: 0x71A86D8 VA: 0x71A86D8 Slot: 5
	public virtual bool CanCheckLanguageAvailability() { }

	// RVA: 0x71A86E0 Offset: 0x71A86E0 VA: 0x71A86E0 Slot: 6
	public virtual bool get_ShouldWaitForReady() { }

	// RVA: 0x71A86E8 Offset: 0x71A86E8 VA: 0x71A86E8 Slot: 7
	public virtual bool get_AutoRestart() { }

	// RVA: 0x71A86F0 Offset: 0x71A86F0 VA: 0x71A86F0 Slot: 8
	public virtual void set_AutoRestart(bool value) { }

	// RVA: 0x71A86F4 Offset: 0x71A86F4 VA: 0x71A86F4 Slot: 9
	public virtual bool get_MaximizeStandby() { }

	// RVA: 0x71A86FC Offset: 0x71A86FC VA: 0x71A86FC Slot: 10
	public virtual void set_MaximizeStandby(bool value) { }

	// RVA: 0x71A8700 Offset: 0x71A8700 VA: 0x71A8700 Slot: 11
	public virtual bool get_CanChangeDictationMode() { }

	[CompilerGenerated]
	// RVA: 0x71A8708 Offset: 0x71A8708 VA: 0x71A8708 Slot: 12
	public virtual bool get_DictationMode() { }

	[CompilerGenerated]
	// RVA: 0x71A8710 Offset: 0x71A8710 VA: 0x71A8710 Slot: 13
	public virtual void set_DictationMode(bool value) { }

	// RVA: 0x71A8718 Offset: 0x71A8718 VA: 0x71A8718 Slot: 14
	public virtual bool get_CanChangePreferOffline() { }

	[CompilerGenerated]
	// RVA: 0x71A8720 Offset: 0x71A8720 VA: 0x71A8720 Slot: 15
	public virtual bool get_PreferOffline() { }

	[CompilerGenerated]
	// RVA: 0x71A8728 Offset: 0x71A8728 VA: 0x71A8728 Slot: 16
	public virtual void set_PreferOffline(bool value) { }

	// RVA: 0x71A8730 Offset: 0x71A8730 VA: 0x71A8730 Slot: 17
	public virtual bool get_CanEnforceOnDevice() { }

	[CompilerGenerated]
	// RVA: 0x71A8738 Offset: 0x71A8738 VA: 0x71A8738 Slot: 18
	public virtual bool get_EnforceOnDevice() { }

	[CompilerGenerated]
	// RVA: 0x71A8740 Offset: 0x71A8740 VA: 0x71A8740 Slot: 19
	public virtual void set_EnforceOnDevice(bool value) { }

	[CompilerGenerated]
	// RVA: 0x71A8748 Offset: 0x71A8748 VA: 0x71A8748 Slot: 20
	public virtual bool get_ReportPartialResults() { }

	[CompilerGenerated]
	// RVA: 0x71A8750 Offset: 0x71A8750 VA: 0x71A8750 Slot: 21
	public virtual void set_ReportPartialResults(bool value) { }

	[CompilerGenerated]
	// RVA: 0x71A8758 Offset: 0x71A8758 VA: 0x71A8758 Slot: 22
	public virtual bool get_Debug() { }

	[CompilerGenerated]
	// RVA: 0x71A8760 Offset: 0x71A8760 VA: 0x71A8760 Slot: 23
	public virtual void set_Debug(bool value) { }

	// RVA: 0x71A8768 Offset: 0x71A8768 VA: 0x71A8768 Slot: 24
	public virtual void SetForceStopOnErrors(string[] errors) { }

	// RVA: 0x71A876C Offset: 0x71A876C VA: 0x71A876C Slot: 25
	public virtual bool RestartOnError(string error, bool restart) { }

	// RVA: 0x71A8774 Offset: 0x71A8774 VA: 0x71A8774 Slot: 26
	public virtual bool GetAvailableLanguages() { }

	// RVA: 0x71A877C Offset: 0x71A877C VA: 0x71A877C Slot: 27
	public virtual bool get_CanInstallLanguages() { }

	// RVA: 0x71A8784 Offset: 0x71A8784 VA: 0x71A8784 Slot: 28
	public virtual bool get_WillReportDuringLanguageInstalls() { }

	// RVA: 0x71A878C Offset: 0x71A878C VA: 0x71A878C Slot: 29
	public virtual bool InstallLanguage(string language) { }

	// RVA: 0x71A8794 Offset: 0x71A8794 VA: 0x71A8794 Slot: 30
	protected virtual void SetUnitySendMessageGameObjectName(string name) { }

	// RVA: 0x71A8798 Offset: 0x71A8798 VA: 0x71A8798 Slot: 31
	public virtual Nullable<bool> GetAuthStatus() { }

	// RVA: 0x71A87A0 Offset: 0x71A87A0 VA: 0x71A87A0 Slot: 32
	public virtual void RequestAuth() { }

	// RVA: 0x71A8810 Offset: 0x71A8810 VA: 0x71A8810 Slot: 33
	public virtual bool SetLocale(string locale) { }

	// RVA: 0x71A8818 Offset: 0x71A8818 VA: 0x71A8818 Slot: 34
	public virtual bool IsRecordingAndRecognizing() { }

	// RVA: 0x71A8820 Offset: 0x71A8820 VA: 0x71A8820 Slot: 35
	public virtual bool StartRecordingAndRecognizing() { }

	// RVA: 0x71A8828 Offset: 0x71A8828 VA: 0x71A8828 Slot: 36
	public virtual bool StopRecordingAndRecognizing() { }

	// RVA: 0x71A8830 Offset: 0x71A8830 VA: 0x71A8830
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Impl_iOS : SpeechRecognition.Impl // TypeDefIndex: 38984
{

	// Properties
	public override bool CanChangeDictationMode { get; }
	public override bool DictationMode { get; set; }
	public override bool CanChangePreferOffline { get; }
	public override bool PreferOffline { get; set; }

	// Methods

	// RVA: 0x71A8838 Offset: 0x71A8838 VA: 0x71A8838 Slot: 4
	public override bool SupportRecordAndRecognize() { }

	// RVA: 0x71A8870 Offset: 0x71A8870 VA: 0x71A8870 Slot: 30
	protected override void SetUnitySendMessageGameObjectName(string name) { }

	// RVA: 0x71A88C4 Offset: 0x71A88C4 VA: 0x71A88C4 Slot: 11
	public override bool get_CanChangeDictationMode() { }

	// RVA: 0x71A88CC Offset: 0x71A88CC VA: 0x71A88CC Slot: 12
	public override bool get_DictationMode() { }

	// RVA: 0x71A88D4 Offset: 0x71A88D4 VA: 0x71A88D4 Slot: 13
	public override void set_DictationMode(bool value) { }

	// RVA: 0x71A88D8 Offset: 0x71A88D8 VA: 0x71A88D8 Slot: 14
	public override bool get_CanChangePreferOffline() { }

	// RVA: 0x71A88E0 Offset: 0x71A88E0 VA: 0x71A88E0 Slot: 15
	public override bool get_PreferOffline() { }

	// RVA: 0x71A88E8 Offset: 0x71A88E8 VA: 0x71A88E8 Slot: 16
	public override void set_PreferOffline(bool value) { }

	// RVA: 0x71A88EC Offset: 0x71A88EC VA: 0x71A88EC Slot: 5
	public override bool CanCheckLanguageAvailability() { }

	// RVA: 0x71A88F4 Offset: 0x71A88F4 VA: 0x71A88F4 Slot: 26
	public override bool GetAvailableLanguages() { }

	// RVA: 0x71A8B64 Offset: 0x71A8B64 VA: 0x71A8B64
	private static Nullable<bool> Convert(int authStatus) { }

	// RVA: 0x71A8C04 Offset: 0x71A8C04 VA: 0x71A8C04 Slot: 31
	public override Nullable<bool> GetAuthStatus() { }

	// RVA: 0x71A8CB0 Offset: 0x71A8CB0 VA: 0x71A8CB0 Slot: 32
	public override void RequestAuth() { }

	// RVA: 0x71A8CB8 Offset: 0x71A8CB8 VA: 0x71A8CB8
	public void OnSpeechRecognitionAuthorizationResponse(string authStatusStr) { }

	// RVA: 0x71A8DE4 Offset: 0x71A8DE4 VA: 0x71A8DE4 Slot: 33
	public override bool SetLocale(string locale) { }

	// RVA: 0x71A8E58 Offset: 0x71A8E58 VA: 0x71A8E58 Slot: 34
	public override bool IsRecordingAndRecognizing() { }

	// RVA: 0x71A8E90 Offset: 0x71A8E90 VA: 0x71A8E90 Slot: 35
	public override bool StartRecordingAndRecognizing() { }

	// RVA: 0x71A8EC8 Offset: 0x71A8EC8 VA: 0x71A8EC8 Slot: 36
	public override bool StopRecordingAndRecognizing() { }

	// RVA: 0x71A8F00 Offset: 0x71A8F00 VA: 0x71A8F00
	public void OnRecordedAndRecognizedText(string text) { }

	// RVA: 0x71A92A0 Offset: 0x71A92A0 VA: 0x71A92A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class _ // TypeDefIndex: 38980
{

	// Methods

	// RVA: 0x71A8854 Offset: 0x71A8854 VA: 0x71A8854
	public static extern bool supportSpeechRecognition() { }

	// RVA: 0x71A889C Offset: 0x71A889C VA: 0x71A889C
	public static extern void setSpeechRecognitionHandler(string name) { }

	// RVA: 0x71A8CAC Offset: 0x71A8CAC VA: 0x71A8CAC
	public static extern int getAuthorizationStatusForSpeechRecognition() { }

	// RVA: 0x71A8CB4 Offset: 0x71A8CB4 VA: 0x71A8CB4
	public static extern void requestAuthorizationForSpeechRecognition() { }

	// RVA: 0x71A8B30 Offset: 0x71A8B30 VA: 0x71A8B30
	public static extern string getSupportedLocales() { }

	// RVA: 0x71A8E20 Offset: 0x71A8E20 VA: 0x71A8E20
	public static extern bool setLocale(string locale) { }

	// RVA: 0x71A8E74 Offset: 0x71A8E74 VA: 0x71A8E74
	public static extern bool isRecordingAndRecognizing() { }

	// RVA: 0x71A8EAC Offset: 0x71A8EAC VA: 0x71A8EAC
	public static extern bool startRecordingAndRecognizing() { }

	// RVA: 0x71A8EE4 Offset: 0x71A8EE4 VA: 0x71A8EE4
	public static extern bool stopRecordingAndRecognizing() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private static class AuthStatus // TypeDefIndex: 38981
{

	// Fields
	public const int NotDetermined = 0;
	public const int Denied = 1;
	public const int Restricted = 2;
	public const int Authorized = 3;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class SupportedLanguagesResult // TypeDefIndex: 38982
{

	// Fields
	public string[] supportedLocales; // 0x10

	// Methods

	// RVA: 0x71A92A8 Offset: 0x71A92A8 VA: 0x71A92A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[Serializable]
private class SpeechRecognitionResult // TypeDefIndex: 38983
{

	// Fields
	public bool isFinal; // 0x10
	public string error; // 0x18
	public string bestTranscription; // 0x20
	public string[] transcriptions; // 0x28

	// Methods

	// RVA: 0x71A92B0 Offset: 0x71A92B0 VA: 0x71A92B0
	public void .ctor() { }
}
