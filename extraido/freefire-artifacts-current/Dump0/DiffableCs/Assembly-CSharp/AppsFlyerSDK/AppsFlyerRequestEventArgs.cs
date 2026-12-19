// Dll : Assembly-CSharp.dll
// Namespace: AppsFlyerSDK
public class AppsFlyerRequestEventArgs : EventArgs // TypeDefIndex: 1526
{

	// Fields
	[CompilerGenerated]
	private readonly int <statusCode>k__BackingField; // 0x10
	[CompilerGenerated]
	private readonly string <errorDescription>k__BackingField; // 0x18

	// Properties
	public int statusCode { get; }
	public string errorDescription { get; }

	// Methods

	// RVA: 0x2108CDC Offset: 0x2108CDC VA: 0x2108CDC
	public void .ctor(int code, string description) { }

	[CompilerGenerated]
	// RVA: 0x2109130 Offset: 0x2109130 VA: 0x2109130
	public int get_statusCode() { }

	[CompilerGenerated]
	// RVA: 0x2109138 Offset: 0x2109138 VA: 0x2109138
	public string get_errorDescription() { }
}
