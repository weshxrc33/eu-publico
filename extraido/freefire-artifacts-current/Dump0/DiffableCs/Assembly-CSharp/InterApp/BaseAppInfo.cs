// Dll : Assembly-CSharp.dll
// Namespace: InterApp
public class BaseAppInfo // TypeDefIndex: 931
{

	// Fields
	protected static readonly string[] EMPTY_STRING_ARRAY; // 0x0

	// Properties
	public string[] URLSchemes { get; }
	public string[] BundleIdentifiers { get; }
	public virtual string[] URLSchemes_iOS { get; }
	public virtual string URLScheme_Android { get; }
	public virtual string[] BundleIdentifiers_iOS { get; }
	public virtual string[] BundleIdentifiers_Android { get; }

	// Methods

	// RVA: 0x15927D4 Offset: 0x15927D4 VA: 0x15927D4
	public string[] get_URLSchemes() { }

	// RVA: 0x1592804 Offset: 0x1592804 VA: 0x1592804
	public string[] get_BundleIdentifiers() { }

	// RVA: 0x1592834 Offset: 0x1592834 VA: 0x1592834 Slot: 4
	public virtual string[] get_URLSchemes_iOS() { }

	// RVA: 0x15928B0 Offset: 0x15928B0 VA: 0x15928B0 Slot: 5
	public virtual string get_URLScheme_Android() { }

	// RVA: 0x15928FC Offset: 0x15928FC VA: 0x15928FC Slot: 6
	public virtual string[] get_BundleIdentifiers_iOS() { }

	// RVA: 0x1592978 Offset: 0x1592978 VA: 0x1592978 Slot: 7
	public virtual string[] get_BundleIdentifiers_Android() { }

	// RVA: 0x15929F4 Offset: 0x15929F4 VA: 0x15929F4 Slot: 8
	public virtual bool CanLaunch() { }

	// RVA: 0x1592B7C Offset: 0x1592B7C VA: 0x1592B7C Slot: 9
	public virtual bool CanShareText() { }

	// RVA: 0x1592B84 Offset: 0x1592B84 VA: 0x1592B84 Slot: 10
	public virtual void ShareText(string text) { }

	// RVA: 0x1592B88 Offset: 0x1592B88 VA: 0x1592B88 Slot: 11
	public virtual bool CanShareImage() { }

	// RVA: 0x1592B90 Offset: 0x1592B90 VA: 0x1592B90 Slot: 12
	public virtual void ShareImage(string filePath) { }

	// RVA: 0x1592B94 Offset: 0x1592B94 VA: 0x1592B94 Slot: 13
	public virtual bool CanShareVideo() { }

	// RVA: 0x1592B9C Offset: 0x1592B9C VA: 0x1592B9C Slot: 14
	public virtual void ShareVideo(string identifier, Action<int, string> callback) { }

	// RVA: 0x1592BA0 Offset: 0x1592BA0 VA: 0x1592BA0
	public void .ctor() { }

	// RVA: 0x1592BA8 Offset: 0x1592BA8 VA: 0x1592BA8
	private static void .cctor() { }
}
