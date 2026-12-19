// Dll : Assembly-CSharp.dll
// Namespace: GCommon.Audio
public sealed class PlayOnAudioAsyncLoaded : MulticastDelegate // TypeDefIndex: 39506
{

	// Methods

	// RVA: 0x731D2F0 Offset: 0x731D2F0 VA: 0x731D2F0
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x731D414 Offset: 0x731D414 VA: 0x731D414 Slot: 13
	public virtual void Invoke(AudioAsyncLoadData loadData);

	// RVA: 0x731D428 Offset: 0x731D428 VA: 0x731D428 Slot: 14
	public virtual IAsyncResult BeginInvoke(AudioAsyncLoadData loadData, AsyncCallback callback, object object);

	// RVA: 0x731D478 Offset: 0x731D478 VA: 0x731D478 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
