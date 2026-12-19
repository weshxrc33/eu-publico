// Dll : Assembly-CSharp.dll
// Namespace: COW
public class PhotoFXPlayer // TypeDefIndex: 18191
{

	// Fields
	private Camera m_Camera; // 0x10
	private GameObject m_FxInstance; // 0x18
	private string m_CurFxResName; // 0x20
	private ResourceID m_LoadedFxResId; // 0x28
	private ResourceID m_LoadingFxResId; // 0x2C
	private uint m_AsyncLoadTicket; // 0x30

	// Methods

	// RVA: 0x267CC0C Offset: 0x267CC0C VA: 0x267CC0C
	public void SetCamera(Camera targetCamera) { }

	// RVA: 0x267CF58 Offset: 0x267CF58 VA: 0x267CF58
	public void Play(string fxResName, Camera targetCamera) { }

	// RVA: 0x267D6F4 Offset: 0x267D6F4 VA: 0x267D6F4
	private void OnFxLoaded(uint ticket, bool success, Object obj) { }

	// RVA: 0x267CDC8 Offset: 0x267CDC8 VA: 0x267CDC8
	private void SetupFxInstance() { }

	// RVA: 0x267D5FC Offset: 0x267D5FC VA: 0x267D5FC
	private static ResourceID ResolveFxResId(string fxResName) { }

	// RVA: 0x267D40C Offset: 0x267D40C VA: 0x267D40C
	public void Stop() { }

	// RVA: 0x267DA70 Offset: 0x267DA70 VA: 0x267DA70
	public void .ctor() { }
}
