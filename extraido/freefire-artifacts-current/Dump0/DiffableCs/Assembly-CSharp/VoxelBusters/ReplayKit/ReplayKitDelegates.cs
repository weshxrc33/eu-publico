// Dll : Assembly-CSharp.dll
// Namespace: VoxelBusters.ReplayKit
public class ReplayKitDelegates // TypeDefIndex: 1032
{

	// Methods

	// RVA: 0x17C882C Offset: 0x17C882C VA: 0x17C882C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class InitialiseCallback : MulticastDelegate // TypeDefIndex: 1023
{

	// Methods

	// RVA: 0x17C88E8 Offset: 0x17C88E8 VA: 0x17C88E8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x17C898C Offset: 0x17C898C VA: 0x17C898C Slot: 13
	public virtual void Invoke(ReplayKitInitialisationState state, string message);

	// RVA: 0x17C89A0 Offset: 0x17C89A0 VA: 0x17C89A0 Slot: 14
	public virtual IAsyncResult BeginInvoke(ReplayKitInitialisationState state, string message, AsyncCallback callback, object object);

	// RVA: 0x17C8A60 Offset: 0x17C8A60 VA: 0x17C8A60 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class PreviewStateChangedCallback : MulticastDelegate // TypeDefIndex: 1024
{

	// Methods

	// RVA: 0x17C8B20 Offset: 0x17C8B20 VA: 0x17C8B20
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x17C8BC4 Offset: 0x17C8BC4 VA: 0x17C8BC4 Slot: 13
	public virtual void Invoke(ReplayKitPreviewState state, string message);

	// RVA: 0x17C8BD8 Offset: 0x17C8BD8 VA: 0x17C8BD8 Slot: 14
	public virtual IAsyncResult BeginInvoke(ReplayKitPreviewState state, string message, AsyncCallback callback, object object);

	// RVA: 0x17C8C98 Offset: 0x17C8C98 VA: 0x17C8C98 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class RecordingUIActionChangedCallback : MulticastDelegate // TypeDefIndex: 1025
{

	// Methods

	// RVA: 0x17C8D14 Offset: 0x17C8D14 VA: 0x17C8D14
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x17C8DB8 Offset: 0x17C8DB8 VA: 0x17C8DB8 Slot: 13
	public virtual void Invoke(RecordingUIAction action);

	// RVA: 0x17C8DCC Offset: 0x17C8DCC VA: 0x17C8DCC Slot: 14
	public virtual IAsyncResult BeginInvoke(RecordingUIAction action, AsyncCallback callback, object object);

	// RVA: 0x17C8E88 Offset: 0x17C8E88 VA: 0x17C8E88 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRecordingPreviewAvailable : MulticastDelegate // TypeDefIndex: 1026
{

	// Methods

	// RVA: 0x17C8F80 Offset: 0x17C8F80 VA: 0x17C8F80
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x17C903C Offset: 0x17C903C VA: 0x17C903C Slot: 13
	public virtual void Invoke(string path, string error);

	// RVA: 0x17C9050 Offset: 0x17C9050 VA: 0x17C9050 Slot: 14
	public virtual IAsyncResult BeginInvoke(string path, string error, AsyncCallback callback, object object);

	// RVA: 0x17C90AC Offset: 0x17C90AC VA: 0x17C90AC Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnRecordActionCallback : MulticastDelegate // TypeDefIndex: 1027
{

	// Methods

	// RVA: 0x17C916C Offset: 0x17C916C VA: 0x17C916C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x17C9210 Offset: 0x17C9210 VA: 0x17C9210 Slot: 13
	public virtual void Invoke(bool result, string message);

	// RVA: 0x17C9224 Offset: 0x17C9224 VA: 0x17C9224 Slot: 14
	public virtual IAsyncResult BeginInvoke(bool result, string message, AsyncCallback callback, object object);

	// RVA: 0x17C92E4 Offset: 0x17C92E4 VA: 0x17C92E4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnThumbnailCallback : MulticastDelegate // TypeDefIndex: 1028
{

	// Methods

	// RVA: 0x17C93DC Offset: 0x17C93DC VA: 0x17C93DC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x17C9498 Offset: 0x17C9498 VA: 0x17C9498 Slot: 13
	public virtual void Invoke(string input, string output);

	// RVA: 0x17C94AC Offset: 0x17C94AC VA: 0x17C94AC Slot: 14
	public virtual IAsyncResult BeginInvoke(string input, string output, AsyncCallback callback, object object);

	// RVA: 0x17C9508 Offset: 0x17C9508 VA: 0x17C9508 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnVideoInfoCallback : MulticastDelegate // TypeDefIndex: 1029
{

	// Methods

	// RVA: 0x17C9634 Offset: 0x17C9634 VA: 0x17C9634
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x17C96F0 Offset: 0x17C96F0 VA: 0x17C96F0 Slot: 13
	public virtual void Invoke(string path, string size, string duration);

	// RVA: 0x17C9704 Offset: 0x17C9704 VA: 0x17C9704 Slot: 14
	public virtual IAsyncResult BeginInvoke(string path, string size, string duration, AsyncCallback callback, object object);

	// RVA: 0x17C9760 Offset: 0x17C9760 VA: 0x17C9760 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnVideoMuxerActionCallback : MulticastDelegate // TypeDefIndex: 1030
{

	// Methods

	// RVA: 0x17C97EC Offset: 0x17C97EC VA: 0x17C97EC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x17C9890 Offset: 0x17C9890 VA: 0x17C9890 Slot: 13
	public virtual void Invoke(int result, int progress);

	// RVA: 0x17C98A4 Offset: 0x17C98A4 VA: 0x17C98A4 Slot: 14
	public virtual IAsyncResult BeginInvoke(int result, int progress, AsyncCallback callback, object object);

	// RVA: 0x17C9970 Offset: 0x17C9970 VA: 0x17C9970 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnAudioEncodeProgressCallback : MulticastDelegate // TypeDefIndex: 1031
{

	// Methods

	// RVA: 0x17C99EC Offset: 0x17C99EC VA: 0x17C99EC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x17C9A90 Offset: 0x17C9A90 VA: 0x17C9A90 Slot: 13
	public virtual void Invoke(int progress);

	// RVA: 0x17C9AA4 Offset: 0x17C9AA4 VA: 0x17C9AA4 Slot: 14
	public virtual IAsyncResult BeginInvoke(int progress, AsyncCallback callback, object object);

	// RVA: 0x17C9B60 Offset: 0x17C9B60 VA: 0x17C9B60 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}
