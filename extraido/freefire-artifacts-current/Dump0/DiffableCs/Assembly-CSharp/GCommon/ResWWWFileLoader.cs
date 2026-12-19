// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResWWWFileLoader : ResWithTimeoutFileLoader // TypeDefIndex: 39166
{

	// Fields
	public WWW HttpWWW; // 0x58
	public Action<WWW, ResWWWFileLoader> OnLoaded; // 0x60
	public ResDownloadType DownloadType; // 0x68

	// Methods

	// RVA: 0x721100C Offset: 0x721100C VA: 0x721100C Slot: 7
	protected override void OnStart(float time) { }

	// RVA: 0x72110F4 Offset: 0x72110F4 VA: 0x72110F4 Slot: 10
	public override bool HasStarted() { }

	// RVA: 0x7211104 Offset: 0x7211104 VA: 0x7211104 Slot: 6
	public override bool IsFinished() { }

	// RVA: 0x7211118 Offset: 0x7211118 VA: 0x7211118 Slot: 11
	protected override void OnUpdate(float time) { }

	// RVA: 0x7211208 Offset: 0x7211208 VA: 0x7211208 Slot: 8
	protected override void OnDispose() { }

	// RVA: 0x721124C Offset: 0x721124C VA: 0x721124C Slot: 9
	protected override void OnNotify() { }

	// RVA: 0x72113A0 Offset: 0x72113A0 VA: 0x72113A0
	public void .ctor() { }
}
