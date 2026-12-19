// Dll : mscorlib.dll
// Namespace: System.Runtime.Remoting
[ComVisible(true)]
public static class RemotingConfiguration // TypeDefIndex: 40593
{

	// Fields
	private static string applicationID; // 0x0
	private static string applicationName; // 0x8
	private static string processGuid; // 0x10
	private static bool defaultConfigRead; // 0x18
	private static bool defaultDelayedConfigRead; // 0x19
	private static CustomErrorsModes _errorMode; // 0x1C
	private static Hashtable wellKnownClientEntries; // 0x20
	private static Hashtable activatedClientEntries; // 0x28
	private static Hashtable wellKnownServiceEntries; // 0x30
	private static Hashtable activatedServiceEntries; // 0x38
	private static Hashtable channelTemplates; // 0x40
	private static Hashtable clientProviderTemplates; // 0x48
	private static Hashtable serverProviderTemplates; // 0x50

	// Properties
	public static string ApplicationName { get; set; }
	public static string ProcessId { get; }

	// Methods

	// RVA: 0x89F8F48 Offset: 0x89F8F48 VA: 0x89F8F48
	public static string get_ApplicationName() { }

	// RVA: 0x89F8FC4 Offset: 0x89F8FC4 VA: 0x89F8FC4
	public static void set_ApplicationName(string value) { }

	// RVA: 0x89F9030 Offset: 0x89F9030 VA: 0x89F9030
	public static string get_ProcessId() { }

	// RVA: 0x89F9110 Offset: 0x89F9110 VA: 0x89F9110
	internal static void LoadDefaultDelayedChannels() { }

	// RVA: 0x89F9524 Offset: 0x89F9524 VA: 0x89F9524
	public static bool IsActivationAllowed(Type svrType) { }

	// RVA: 0x89F9694 Offset: 0x89F9694 VA: 0x89F9694
	public static ActivatedClientTypeEntry IsRemotelyActivatedClientType(Type svrType) { }

	// RVA: 0x89F985C Offset: 0x89F985C VA: 0x89F985C
	public static WellKnownClientTypeEntry IsWellKnownClientType(Type svrType) { }

	// RVA: 0x89F9A24 Offset: 0x89F9A24 VA: 0x89F9A24
	public static void RegisterActivatedClientType(ActivatedClientTypeEntry entry) { }

	// RVA: 0x89F9D10 Offset: 0x89F9D10 VA: 0x89F9D10
	public static void RegisterActivatedServiceType(ActivatedServiceTypeEntry entry) { }

	// RVA: 0x89F9E84 Offset: 0x89F9E84 VA: 0x89F9E84
	public static void RegisterWellKnownClientType(WellKnownClientTypeEntry entry) { }

	// RVA: 0x89FA170 Offset: 0x89FA170 VA: 0x89FA170
	public static void RegisterWellKnownServiceType(WellKnownServiceTypeEntry entry) { }

	// RVA: 0x89FA44C Offset: 0x89FA44C VA: 0x89FA44C
	internal static void RegisterChannelTemplate(ChannelData channel) { }

	// RVA: 0x89FA4F8 Offset: 0x89FA4F8 VA: 0x89FA4F8
	internal static void RegisterClientProviderTemplate(ProviderData prov) { }

	// RVA: 0x89FA5A4 Offset: 0x89FA5A4 VA: 0x89FA5A4
	internal static void RegisterServerProviderTemplate(ProviderData prov) { }

	// RVA: 0x89FA650 Offset: 0x89FA650 VA: 0x89FA650
	internal static void RegisterChannels(ArrayList channels, bool onlyDelayed) { }

	// RVA: 0x89FC868 Offset: 0x89FC868 VA: 0x89FC868
	internal static void RegisterTypes(ArrayList types) { }

	// RVA: 0x89FCDA4 Offset: 0x89FCDA4 VA: 0x89FCDA4
	public static bool CustomErrorsEnabled(bool isLocalRequest) { }

	// RVA: 0x89FCE68 Offset: 0x89FCE68 VA: 0x89FCE68
	internal static void SetCustomErrorsMode(string mode) { }

	// RVA: 0x89FD0C0 Offset: 0x89FD0C0 VA: 0x89FD0C0
	private static void .cctor() { }
}
