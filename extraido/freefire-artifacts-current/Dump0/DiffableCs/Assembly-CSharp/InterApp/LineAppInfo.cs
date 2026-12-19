// Dll : Assembly-CSharp.dll
// Namespace: InterApp
public class LineAppInfo : BaseAppInfo // TypeDefIndex: 941
{

	// Fields
	public static readonly string URL_SCHEME; // 0x0
	private const string ANDROID_PACKAGE_NAME = "jp.naver.line.android";
	private const string ANDROID_SEND_TO_ACTIVITY_NAME = "com.linecorp.line.share.common.view.FullPickerLaunchActivity";

	// Properties
	public override string[] URLSchemes_iOS { get; }
	public override string URLScheme_Android { get; }
	public override string[] BundleIdentifiers_Android { get; }

	// Methods

	// RVA: 0x16BB444 Offset: 0x16BB444 VA: 0x16BB444 Slot: 4
	public override string[] get_URLSchemes_iOS() { }

	// RVA: 0x16BB4F0 Offset: 0x16BB4F0 VA: 0x16BB4F0 Slot: 5
	public override string get_URLScheme_Android() { }

	// RVA: 0x16BB56C Offset: 0x16BB56C VA: 0x16BB56C Slot: 7
	public override string[] get_BundleIdentifiers_Android() { }

	// RVA: 0x16BB5FC Offset: 0x16BB5FC VA: 0x16BB5FC Slot: 9
	public override bool CanShareText() { }

	// RVA: 0x16BB62C Offset: 0x16BB62C VA: 0x16BB62C Slot: 10
	public override void ShareText(string text) { }

	// RVA: 0x16BB824 Offset: 0x16BB824 VA: 0x16BB824 Slot: 11
	public override bool CanShareImage() { }

	// RVA: 0x16BB854 Offset: 0x16BB854 VA: 0x16BB854 Slot: 12
	public override void ShareImage(string filePath) { }

	// RVA: 0x16BAFC4 Offset: 0x16BAFC4 VA: 0x16BAFC4
	public void .ctor() { }

	// RVA: 0x16BBAC8 Offset: 0x16BBAC8 VA: 0x16BBAC8
	private static void .cctor() { }
}
