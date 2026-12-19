// Dll : Assembly-CSharp.dll
// Namespace: GarenaMSDK
public static class SDKIAPManager // TypeDefIndex: 39670
{

	// Fields
	private static readonly Dictionary<int, int> _TaskTypes; // 0x0
	private static List<SDKIAPTaskInstance> _Tasks; // 0x8
	private static SDKIAPTaskInstance _PendingTask; // 0x10
	private static SDKIAPManager.SDKIAPManagerConfiguration _Configuration; // 0x18

	// Properties
	public static bool Pending { get; }
	public static SDKIAPManager.SDKIAPManagerConfiguration Configuration { get; set; }

	// Methods

	// RVA: 0x734A610 Offset: 0x734A610 VA: 0x734A610
	public static bool get_Pending() { }

	// RVA: 0x734A78C Offset: 0x734A78C VA: 0x734A78C
	public static SDKIAPManager.SDKIAPManagerConfiguration get_Configuration() { }

	// RVA: 0x734A830 Offset: 0x734A830 VA: 0x734A830
	public static void set_Configuration(SDKIAPManager.SDKIAPManagerConfiguration value) { }

	// RVA: 0x734A924 Offset: 0x734A924 VA: 0x734A924
	private static void DestroyTask(SDKIAPTaskInstance taskInstance) { }

	// RVA: 0x734AB20 Offset: 0x734AB20 VA: 0x734AB20
	private static bool ExecuteTask(SDKIAPTaskInstance taskInstance) { }

	// RVA: 0x734AF68 Offset: 0x734AF68 VA: 0x734AF68
	private static bool ProcessTask(SDKIAPTaskInstance taskInstance) { }

	// RVA: -1 Offset: -1
	private static bool CanFinishWith<T>(T t, SDKIAPTaskInstance i) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79A8554 Offset: 0x79A8554 VA: 0x79A8554
	|-SDKIAPManager.CanFinishWith<object>
	*/

	// RVA: -1 Offset: -1
	internal static void Finish<T>(T t, Action<T> callback) { }
	/* GenericInstMethod :
	|
	|-RVA: 0x79A8624 Offset: 0x79A8624 VA: 0x79A8624
	|-SDKIAPManager.Finish<object>
	*/

	// RVA: 0x734B758 Offset: 0x734B758 VA: 0x734B758
	internal static void TaskInstanceStateChanged(SDKIAPTaskInstance task, SDKIAPTaskState prev, SDKIAPTaskState next) { }

	// RVA: 0x734B9B8 Offset: 0x734B9B8 VA: 0x734B9B8
	public static bool ClearTransactions(SDKIAPTaskInfo info, Action<SDKIAPTaskResult, SDKIAP_iOS.IAPPayRequestInfo> success, Action<SDKIAPTaskResult, SDKIAP_iOS.IAPPayRequestInfo> failure) { }

	// RVA: 0x734BD48 Offset: 0x734BD48 VA: 0x734BD48
	public static bool LoadIAPItems(SDKIAPTaskInfo info, Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.IAPItem[]> done, int rebateID = 0, bool allItems = false) { }

	// RVA: 0x734C01C Offset: 0x734C01C VA: 0x734C01C
	public static bool LoadRebateOptions(SDKIAPTaskInfo info, Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.RebateOption[]> done, bool force = false) { }

	// RVA: 0x734C2D4 Offset: 0x734C2D4 VA: 0x734C2D4
	public static bool LoadSomeIAPItems(SDKIAPTaskInfo info, int[] productIds, long[] rebateIds, Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.IAPItem[]> done) { }

	// RVA: 0x734C5BC Offset: 0x734C5BC VA: 0x734C5BC
	public static bool LoadSomeRebateOptions(SDKIAPTaskInfo info, long[] rebateIds, Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.RebateOption[]> done) { }

	// RVA: 0x734C87C Offset: 0x734C87C VA: 0x734C87C
	public static bool PurchaseNormalProduct(SDKIAPTaskInfo info, Action<SDKIAPTaskInfo, SDKIAPTaskResult, string, int> success, Action<SDKIAPTaskInfo, SDKIAPTaskResult, string> failure, string productIdentifier, int quantity = 1, bool isOfferPersonalized = false) { }

	// RVA: 0x734CB80 Offset: 0x734CB80 VA: 0x734CB80
	public static bool PurchaseRebateOption(SDKIAPTaskInfo info, Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAPManager.RebateOptionPurchaseResult> success, Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAPManager.RebateOptionPurchaseResult> failure, int rebateID, string productIdentifier, bool isOfferPersonalized = false) { }

	// RVA: 0x734CE88 Offset: 0x734CE88 VA: 0x734CE88
	public static bool RedeemRebateOption(SDKIAPTaskInfo info, Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.RebateRedeemResult[]> redeemed, int rebateID) { }

	// RVA: 0x734D144 Offset: 0x734D144 VA: 0x734D144
	public static bool LoadEventConfigs(SDKIAPTaskInfo info, Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.LoadEventConfigsResult> done, bool activeOnly) { }

	// RVA: 0x734D400 Offset: 0x734D400 VA: 0x734D400
	public static bool LoadEventIAPItems(SDKIAPTaskInfo info, Action<SDKIAPTaskInfo, SDKIAPTaskResult, SDKIAP.LoadEventIAPResult> done) { }

	// RVA: 0x734D6A8 Offset: 0x734D6A8 VA: 0x734D6A8
	public static bool PurchaseEventProduct(SDKIAPTaskInfo info, Action<SDKIAPTaskInfo, SDKIAPTaskResult, string, int> success, Action<SDKIAPTaskInfo, SDKIAPTaskResult, string> failure, long eventId, string productIdentifier, int quantity = 1, bool isOfferPersonalized = false) { }

	// RVA: 0x734D9B8 Offset: 0x734D9B8 VA: 0x734D9B8
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class SDKIAPManagerConfiguration // TypeDefIndex: 39667
{

	// Fields
	public bool LocalizePrice; // 0x10
	public int ServerID; // 0x14
	public int RoleID; // 0x18
	public string Region; // 0x20
	public string IpCountry; // 0x28
	public string ProductPrefix_iOS; // 0x30

	// Methods

	// RVA: 0x734DBB0 Offset: 0x734DBB0 VA: 0x734DBB0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class RebateOptionPurchaseResult // TypeDefIndex: 39668
{

	// Fields
	public string ProductIdentifier; // 0x10
	public long RebateID; // 0x18
	public int RemainingDays; // 0x20
	public int Quantity; // 0x24

	// Methods

	// RVA: 0x734DC3C Offset: 0x734DC3C VA: 0x734DC3C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 39669
{

	// Fields
	public Action<SDKIAPTaskResult, SDKIAP_iOS.IAPPayRequestInfo> success; // 0x10
	public Action<SDKIAPTaskResult, SDKIAP_iOS.IAPPayRequestInfo> failure; // 0x18

	// Methods

	// RVA: 0x734BCA8 Offset: 0x734BCA8 VA: 0x734BCA8
	public void .ctor() { }

	// RVA: 0x734DC44 Offset: 0x734DC44 VA: 0x734DC44
	internal void <ClearTransactions>b__0(SDKIAPTaskInfo i, SDKIAPTaskResult r, SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }

	// RVA: 0x734DC6C Offset: 0x734DC6C VA: 0x734DC6C
	internal void <ClearTransactions>b__1(SDKIAPTaskInfo i, SDKIAPTaskResult r, SDKIAP_iOS.IAPPayRequestInfo payRequestInfo) { }
}
