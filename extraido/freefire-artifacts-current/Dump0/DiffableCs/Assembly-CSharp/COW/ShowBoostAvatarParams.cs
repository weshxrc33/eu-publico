// Dll : Assembly-CSharp.dll
// Namespace: COW
public class ShowBoostAvatarParams // TypeDefIndex: 24135
{

	// Fields
	public ShowBoostAvatarParams.CheckBoostStateDelegate CheckBoostState; // 0x10

	// Methods

	// RVA: 0x42AE34C Offset: 0x42AE34C VA: 0x42AE34C
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class CheckBoostStateDelegate : MulticastDelegate // TypeDefIndex: 24134
{

	// Methods

	// RVA: 0x42AE3D8 Offset: 0x42AE3D8 VA: 0x42AE3D8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x42AE47C Offset: 0x42AE47C VA: 0x42AE47C Slot: 13
	public virtual BoostState Invoke(uint itemID);

	// RVA: 0x42AE490 Offset: 0x42AE490 VA: 0x42AE490 Slot: 14
	public virtual IAsyncResult BeginInvoke(uint itemID, AsyncCallback callback, object object);

	// RVA: 0x42AE54C Offset: 0x42AE54C VA: 0x42AE54C Slot: 15
	public virtual BoostState EndInvoke(IAsyncResult result);
}
