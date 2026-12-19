// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
internal sealed class QRCodeMgr_ZXing : QRCodeMgr // TypeDefIndex: 32438
{

	// Fields
	private static readonly object _InstanceLock; // 0x0
	private static QRCodeMgr_ZXing _Instance; // 0x8
	private readonly BarcodeFormat[] _DecodeFormats; // 0x40

	// Properties
	internal static QRCodeMgr_ZXing Instance { get; }
	public override bool CanEncode { get; }
	public override bool CanDecode { get; }

	// Methods

	// RVA: 0x55F4E8C Offset: 0x55F4E8C VA: 0x55F4E8C
	internal static QRCodeMgr_ZXing get_Instance() { }

	// RVA: 0x5608120 Offset: 0x5608120 VA: 0x5608120
	private void .ctor() { }

	// RVA: 0x56081E0 Offset: 0x56081E0 VA: 0x56081E0 Slot: 4
	public override bool get_CanEncode() { }

	// RVA: 0x5608240 Offset: 0x5608240 VA: 0x5608240 Slot: 5
	public override bool get_CanDecode() { }

	// RVA: 0x56082A0 Offset: 0x56082A0 VA: 0x56082A0 Slot: 9
	public override Texture2D Encode(string text, QRCodeMgr.EncodeOptions options) { }

	// RVA: 0x56085E0 Offset: 0x56085E0 VA: 0x56085E0 Slot: 31
	protected override QRCodeMgr.IStreamingDecodeProvider CreateStreamingDecodeProvider() { }

	// RVA: 0x56086C4 Offset: 0x56086C4 VA: 0x56086C4 Slot: 32
	protected override string DecodeOneShot(Color32[] pixels, int width, int height) { }

	// RVA: 0x56087EC Offset: 0x56087EC VA: 0x56087EC
	private static BarcodeReader CreateBarcodeReader(bool tryInverted, BarcodeFormat[] decodeFormats) { }

	// RVA: 0x5608918 Offset: 0x5608918 VA: 0x5608918
	private static void .cctor() { }

	// RVA: 0x5608998 Offset: 0x5608998 VA: 0x5608998
	public bool <>iFixBaseProxy_get_CanEncode() { }

	// RVA: 0x56089EC Offset: 0x56089EC VA: 0x56089EC
	public bool <>iFixBaseProxy_get_CanDecode() { }

	// RVA: 0x5608A48 Offset: 0x5608A48 VA: 0x5608A48
	public Texture2D <>iFixBaseProxy_Encode(string P0, QRCodeMgr.EncodeOptions P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private sealed class ZXingStreamingDecodeProvider : QRCodeMgr.IStreamingDecodeProvider // TypeDefIndex: 32437
{

	// Fields
	private readonly BarcodeFormat[] _DecodeFormats; // 0x10
	private BarcodeReader _BarcodeReader; // 0x18

	// Methods

	// RVA: 0x5608690 Offset: 0x5608690 VA: 0x5608690
	public void .ctor(BarcodeFormat[] decodeFormats) { }

	// RVA: 0x5608ABC Offset: 0x5608ABC VA: 0x5608ABC Slot: 4
	public void Start(QRCodeMgr.DecodeOptions options) { }

	// RVA: 0x5608B80 Offset: 0x5608B80 VA: 0x5608B80 Slot: 5
	public string Decode(QRCodeMgr.FrameBuffer frameBuffer) { }

	// RVA: 0x5608C58 Offset: 0x5608C58 VA: 0x5608C58 Slot: 6
	public void Stop() { }
}
