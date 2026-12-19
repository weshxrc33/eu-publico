// Dll : Assembly-CSharp.dll
// Namespace: COW
internal class UGCCommerceIAPServiceDebug : UGCCommerceIAPServiceBase // TypeDefIndex: 25076
{

	// Fields
	private int m_GemsCount; // 0x18
	private int m_ItemTokenCount; // 0x1C
	private int m_UGCTokenCount; // 0x20
	private UIModelUGCCommerceIAP m_Model; // 0x28

	// Methods

	// RVA: 0x4599A0C Offset: 0x4599A0C VA: 0x4599A0C
	public void .ctor(UIModelUGCCommerceIAP model) { }

	// RVA: 0x4599A40 Offset: 0x4599A40 VA: 0x4599A40
	public void InitDebugData(int gemsCount, int ugcCurrencyCount = 0, string iapDebugUrl = "") { }

	[IteratorStateMachine]
	// RVA: 0x4599B58 Offset: 0x4599B58 VA: 0x4599B58
	private IEnumerator DownloadAndParseCSV(string url) { }

	// RVA: 0x4599C58 Offset: 0x4599C58 VA: 0x4599C58
	private void ParseCSVToStoreItemList(string csvText) { }

	// RVA: 0x459ABE8 Offset: 0x459ABE8 VA: 0x459ABE8 Slot: 16
	public override List<WorkshopProductInfo> RequestStoreData() { }

	// RVA: 0x459AC48 Offset: 0x459AC48 VA: 0x459AC48 Slot: 17
	public override void RequestPurchase(WorkshopProductInfo data, uint count, uint price) { }

	// RVA: 0x459B578 Offset: 0x459B578 VA: 0x459B578 Slot: 18
	public override void RequestExchange(uint gems, uint itemTokens, WorkshopProductInfo data, uint count, uint price) { }

	// RVA: 0x459B7E8 Offset: 0x459B7E8 VA: 0x459B7E8 Slot: 19
	public override UIUGCPaymentController OpenUGCPayment(UIPaymentController.Tab tab, UIPaymentController.PaymentGotoParams param) { }

	// RVA: 0x459B864 Offset: 0x459B864 VA: 0x459B864 Slot: 20
	public override bool OpenInsufficientDiamondsFromExchange(UIUGCHudInternalPurchaseExchangeController ctrl, EInsufficientDiamondsGotoType type, int needGems) { }

	// RVA: 0x459B8E4 Offset: 0x459B8E4 VA: 0x459B8E4 Slot: 21
	public override int GetUserGems() { }

	// RVA: 0x459B944 Offset: 0x459B944 VA: 0x459B944 Slot: 22
	public override int GetUserToken() { }

	// RVA: 0x459B9A8 Offset: 0x459B9A8 VA: 0x459B9A8 Slot: 23
	public override int GetItemTokenCount() { }

	// RVA: 0x459BA08 Offset: 0x459BA08 VA: 0x459BA08 Slot: 24
	public override void SetTokenCount(int tokenCount) { }

	// RVA: 0x459BA70 Offset: 0x459BA70 VA: 0x459BA70 Slot: 25
	public override void Clearup() { }

	// RVA: 0x459A950 Offset: 0x459A950 VA: 0x459A950
	private static long ParseDateTimeToUnixSeconds(string value) { }

	// RVA: 0x459BADC Offset: 0x459BADC VA: 0x459BADC
	public void <>iFixBaseProxy_Clearup() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 25074
{

	// Fields
	public static readonly UGCCommerceIAPServiceDebug.<>c <>9; // 0x0
	public static Comparison<WorkshopProductInfo> <>9__7_0; // 0x8

	// Methods

	// RVA: 0x459BAE0 Offset: 0x459BAE0 VA: 0x459BAE0
	private static void .cctor() { }

	// RVA: 0x459BB44 Offset: 0x459BB44 VA: 0x459BB44
	public void .ctor() { }

	// RVA: 0x459BB4C Offset: 0x459BB4C VA: 0x459BB4C
	internal int <ParseCSVToStoreItemList>b__7_0(WorkshopProductInfo a, WorkshopProductInfo b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <DownloadAndParseCSV>d__6 : IEnumerator<object>, IEnumerator, IDisposable // TypeDefIndex: 25075
{

	// Fields
	private int <>1__state; // 0x10
	private object <>2__current; // 0x18
	public string url; // 0x20
	public UGCCommerceIAPServiceDebug <>4__this; // 0x28
	private UnityWebRequest <www>5__2; // 0x30

	// Properties
	private object System.Collections.Generic.IEnumerator<System.Object>.Current { get; }
	private object System.Collections.IEnumerator.Current { get; }

	// Methods

	[DebuggerHidden]
	// RVA: 0x4599C2C Offset: 0x4599C2C VA: 0x4599C2C
	public void .ctor(int <>1__state) { }

	[DebuggerHidden]
	// RVA: 0x459BB74 Offset: 0x459BB74 VA: 0x459BB74 Slot: 5
	private void System.IDisposable.Dispose() { }

	// RVA: 0x459BC6C Offset: 0x459BC6C VA: 0x459BC6C Slot: 6
	private bool MoveNext() { }

	// RVA: 0x459C054 Offset: 0x459C054 VA: 0x459C054
	private void <>m__Finally1() { }

	[DebuggerHidden]
	// RVA: 0x459C168 Offset: 0x459C168 VA: 0x459C168 Slot: 4
	private object System.Collections.Generic.IEnumerator<System.Object>.get_Current() { }

	[DebuggerHidden]
	// RVA: 0x459C170 Offset: 0x459C170 VA: 0x459C170 Slot: 8
	private void System.Collections.IEnumerator.Reset() { }

	[DebuggerHidden]
	// RVA: 0x459C1B0 Offset: 0x459C1B0 VA: 0x459C1B0 Slot: 7
	private object System.Collections.IEnumerator.get_Current() { }
}
