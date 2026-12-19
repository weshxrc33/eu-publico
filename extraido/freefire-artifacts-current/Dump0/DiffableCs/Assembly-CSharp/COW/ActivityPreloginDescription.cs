// Dll : Assembly-CSharp.dll
// Namespace: COW
[AddComponentMenu("")]
public class ActivityPreloginDescription : ActivityAwardDescription // TypeDefIndex: 14746
{

	// Fields
	private ActivityPreloginDescription.OperateStatus m_OperateStatus; // 0x158

	// Methods

	// RVA: 0x1707FD4 Offset: 0x1707FD4 VA: 0x1707FD4 Slot: 73
	protected override void SetOperateButtonUI() { }

	// RVA: 0x17085A4 Offset: 0x17085A4 VA: 0x17085A4 Slot: 74
	protected override void OnOperate() { }

	// RVA: 0x17088EC Offset: 0x17088EC VA: 0x17088EC
	public void .ctor() { }

	// RVA: 0x1708978 Offset: 0x1708978 VA: 0x1708978
	public void <>iFixBaseProxy_SetOperateButtonUI() { }

	// RVA: 0x170897C Offset: 0x170897C VA: 0x170897C
	public void <>iFixBaseProxy_OnOperate() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private enum OperateStatus // TypeDefIndex: 14744
{

	// Fields
	public int value__; // 0x0
	public const ActivityPreloginDescription.OperateStatus None = 0;
	public const ActivityPreloginDescription.OperateStatus Book = 1;
	public const ActivityPreloginDescription.OperateStatus Booked = 2;
	public const ActivityPreloginDescription.OperateStatus Available = 3;
	public const ActivityPreloginDescription.OperateStatus Received = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 14745
{

	// Fields
	public static readonly ActivityPreloginDescription.<>c <>9; // 0x0
	public static Action<HttpErrorCode, object> <>9__3_0; // 0x8

	// Methods

	// RVA: 0x1708980 Offset: 0x1708980 VA: 0x1708980
	private static void .cctor() { }

	// RVA: 0x17089E4 Offset: 0x17089E4 VA: 0x17089E4
	public void .ctor() { }

	// RVA: 0x17089EC Offset: 0x17089EC VA: 0x17089EC
	internal void <OnOperate>b__3_0(HttpErrorCode errCode, object obj) { }
}
