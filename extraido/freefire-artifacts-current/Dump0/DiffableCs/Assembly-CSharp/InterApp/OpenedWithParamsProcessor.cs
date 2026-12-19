// Dll : Assembly-CSharp.dll
// Namespace: InterApp
public static class OpenedWithParamsProcessor // TypeDefIndex: 951
{

	// Fields
	private static OpenedWithParamsProcessor.EnumProcessStatus _ProcessStatus; // 0x0
	private static List<OpenedWithParamsDelegate> _Delegates; // 0x8
	private static List<OpenedWithParamsProcessor.ISpontaneousMessageHandler> _SpontaneousMessageHandlers; // 0x10

	// Properties
	public static OpenedWithParamsProcessor.EnumProcessStatus ProcessStatus { get; set; }
	public static List<OpenedWithParamsDelegate> Delegates { get; }

	// Methods

	// RVA: 0x16BDF9C Offset: 0x16BDF9C VA: 0x16BDF9C
	public static OpenedWithParamsProcessor.EnumProcessStatus get_ProcessStatus() { }

	// RVA: 0x16BE018 Offset: 0x16BE018 VA: 0x16BE018
	private static void set_ProcessStatus(OpenedWithParamsProcessor.EnumProcessStatus value) { }

	// RVA: 0x16BE0A4 Offset: 0x16BE0A4 VA: 0x16BE0A4
	public static List<OpenedWithParamsDelegate> get_Delegates() { }

	// RVA: 0x16BE120 Offset: 0x16BE120 VA: 0x16BE120
	public static void AddDelegate(OpenedWithParamsDelegate d) { }

	// RVA: 0x16BE2C4 Offset: 0x16BE2C4 VA: 0x16BE2C4
	public static bool HasDelegate(OpenedWithParamsDelegate d) { }

	// RVA: 0x16BE368 Offset: 0x16BE368 VA: 0x16BE368
	public static void RemoveDelegate(OpenedWithParamsDelegate d) { }

	// RVA: 0x16BE4AC Offset: 0x16BE4AC VA: 0x16BE4AC
	public static OpenedWithParamsDelegate.OpenedWithParams Process(Dictionary<string, string> parameters) { }

	// RVA: 0x16BE704 Offset: 0x16BE704 VA: 0x16BE704
	public static void Processed(OpenedWithParamsDelegate.OpenedWithParams openedWithParams) { }

	// RVA: 0x16BE8A4 Offset: 0x16BE8A4 VA: 0x16BE8A4
	public static void OnProcessingQueued() { }

	// RVA: 0x16BE970 Offset: 0x16BE970 VA: 0x16BE970
	public static void OnProcessingDone() { }

	// RVA: 0x16BEA3C Offset: 0x16BEA3C VA: 0x16BEA3C
	public static void RegisterSpontaneousMessageHandler(OpenedWithParamsProcessor.ISpontaneousMessageHandler handler) { }

	// RVA: 0x16BEB78 Offset: 0x16BEB78 VA: 0x16BEB78
	public static void UnregisterSpontaneousMessageHandler(OpenedWithParamsProcessor.ISpontaneousMessageHandler handler) { }

	// RVA: 0x16BEC50 Offset: 0x16BEC50 VA: 0x16BEC50
	public static void TriggerSpontaneousMessage(Dictionary<string, string> msg, bool isSilent) { }

	// RVA: 0x16BEEA4 Offset: 0x16BEEA4 VA: 0x16BEEA4
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum EnumProcessStatus // TypeDefIndex: 949
{

	// Fields
	public int value__; // 0x0
	public const OpenedWithParamsProcessor.EnumProcessStatus None = 0;
	public const OpenedWithParamsProcessor.EnumProcessStatus Queued = 1;
	public const OpenedWithParamsProcessor.EnumProcessStatus Done = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface ISpontaneousMessageHandler // TypeDefIndex: 950
{

	// Methods

	//  Slot: 0
	public abstract void OnSpontaneousMessage(Dictionary<string, string> msg, bool isSilent);
}
