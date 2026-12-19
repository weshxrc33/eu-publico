// Dll : Assembly-CSharp.dll
// Namespace: InterApp
public class TikTokAppInfo : BaseAppInfo // TypeDefIndex: 954
{

	// Fields
	public static readonly string URL_SCHEME; // 0x0

	// Properties
	public override string[] URLSchemes_iOS { get; }
	public override string URLScheme_Android { get; }
	public override string[] BundleIdentifiers_Android { get; }

	// Methods

	// RVA: 0x16BEF9C Offset: 0x16BEF9C VA: 0x16BEF9C Slot: 4
	public override string[] get_URLSchemes_iOS() { }

	// RVA: 0x16BF05C Offset: 0x16BF05C VA: 0x16BF05C Slot: 5
	public override string get_URLScheme_Android() { }

	// RVA: 0x16BF0D8 Offset: 0x16BF0D8 VA: 0x16BF0D8 Slot: 7
	public override string[] get_BundleIdentifiers_Android() { }

	// RVA: 0x16BF198 Offset: 0x16BF198 VA: 0x16BF198 Slot: 8
	public override bool CanLaunch() { }

	// RVA: 0x16BF200 Offset: 0x16BF200 VA: 0x16BF200 Slot: 13
	public override bool CanShareVideo() { }

	// RVA: 0x16BF230 Offset: 0x16BF230 VA: 0x16BF230 Slot: 14
	public override void ShareVideo(string identifier, Action<int, string> callback) { }

	// RVA: 0x16BB0D4 Offset: 0x16BB0D4 VA: 0x16BB0D4
	public void .ctor() { }

	// RVA: 0x16BF30C Offset: 0x16BF30C VA: 0x16BF30C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 952
{

	// Fields
	public Action<int, string> callback; // 0x10

	// Methods

	// RVA: 0x16BF304 Offset: 0x16BF304 VA: 0x16BF304
	public void .ctor() { }

	// RVA: 0x16BF378 Offset: 0x16BF378 VA: 0x16BF378
	internal void <ShareVideo>b__0(int code, string _msg) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_1 // TypeDefIndex: 953
{

	// Fields
	public int code; // 0x10
	public string _msg; // 0x18
	public TikTokAppInfo.<>c__DisplayClass9_0 CS$<>8__locals1; // 0x20

	// Methods

	// RVA: 0x16BF4A0 Offset: 0x16BF4A0 VA: 0x16BF4A0
	public void .ctor() { }

	// RVA: 0x16BF4A8 Offset: 0x16BF4A8 VA: 0x16BF4A8
	internal void <ShareVideo>b__1() { }
}
