// Dll : Assembly-CSharp.dll
// Namespace: InterApp
public class OpenedWithParamsDelegate // TypeDefIndex: 948
{

	// Methods

	// RVA: 0x16BDC98 Offset: 0x16BDC98 VA: 0x16BDC98
	protected static bool Has(Dictionary<string, string> parameters, string key) { }

	// RVA: 0x16BDD68 Offset: 0x16BDD68 VA: 0x16BDD68
	protected static string _(string v) { }

	// RVA: 0x16BDE58 Offset: 0x16BDE58 VA: 0x16BDE58 Slot: 4
	public virtual PlatformUtility.OpenedWith OverrideOpenedWith(PlatformUtility.OpenedWith ow) { }

	// RVA: 0x16BDECC Offset: 0x16BDECC VA: 0x16BDECC Slot: 5
	public virtual void Processed(OpenedWithParamsDelegate.OpenedWithParams openedWithParams) { }

	// RVA: 0x16BDED0 Offset: 0x16BDED0 VA: 0x16BDED0 Slot: 6
	public virtual bool CanProcess(Dictionary<string, string> parameters) { }

	// RVA: 0x16BDED8 Offset: 0x16BDED8 VA: 0x16BDED8 Slot: 7
	public virtual OpenedWithParamsDelegate.OpenedWithParams Process(Dictionary<string, string> parameters) { }

	// RVA: 0x16BDF38 Offset: 0x16BDF38 VA: 0x16BDF38
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class OpenedWithParams // TypeDefIndex: 947
{

	// Fields
	public string DeepLinkUrl; // 0x10
	public string WebViewUrl; // 0x18
	public string WebViewStyle; // 0x20
	public string BrowserUrl; // 0x28
	public Dictionary<string, string> Extras; // 0x30

	// Methods

	// RVA: 0x16BDF40 Offset: 0x16BDF40 VA: 0x16BDF40
	public bool HasValue() { }

	// RVA: 0x16BDF30 Offset: 0x16BDF30 VA: 0x16BDF30
	public void .ctor() { }
}
