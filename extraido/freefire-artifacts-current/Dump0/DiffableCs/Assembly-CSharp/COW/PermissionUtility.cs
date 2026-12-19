// Dll : Assembly-CSharp.dll
// Namespace: COW
public static class PermissionUtility // TypeDefIndex: 14433
{

	// Fields
	private static readonly int[] CRITICAL_PERMISSIONS_NONE; // 0x0
	public static readonly int[] Permissions_Trivial; // 0x8
	private static PermissionUtility.OnPermissionsResult _OnPermissionsResultCallback; // 0x10
	private static int[] _RequestingPermissons; // 0x18
	private static Dictionary<int, bool> _PermissionStatus_iOS; // 0x20
	private static Dictionary<int, bool> _PermissionDetermined_iOS; // 0x28

	// Properties
	public static int[] Permissions_Critical { get; }

	// Methods

	// RVA: 0x162B710 Offset: 0x162B710 VA: 0x162B710
	public static bool CheckPermissions(int[] permissions, Dictionary<int, bool> results) { }

	// RVA: 0x162B8F8 Offset: 0x162B8F8 VA: 0x162B8F8
	public static void UpdatePermissions(int[] permissions, Action<bool> resultCallback) { }

	// RVA: 0x162BB64 Offset: 0x162BB64 VA: 0x162BB64
	public static int[] get_Permissions_Critical() { }

	// RVA: 0x162BC08 Offset: 0x162BC08 VA: 0x162BC08
	public static void RequestCriticalPermissions(PermissionUtility.OnPermissionsResult callback) { }

	// RVA: 0x162BD3C Offset: 0x162BD3C VA: 0x162BD3C
	public static void RequestTrivialPermissions(int[] permissions, PermissionUtility.OnPermissionsResult callback) { }

	// RVA: 0x162B9B8 Offset: 0x162B9B8 VA: 0x162B9B8
	private static void CheckPermissions_iOS(int[] permissions, Action<bool> resultCallback) { }

	// RVA: 0x162BFB8 Offset: 0x162BFB8 VA: 0x162BFB8
	private static void UpdatePermissions_iOS(Action callback) { }

	[IDTag(1)]
	// RVA: 0x162BDF4 Offset: 0x162BDF4 VA: 0x162BDF4
	private static void RequestPermissions_iOS(int[] permissions) { }

	// RVA: 0x162C2D8 Offset: 0x162C2D8 VA: 0x162C2D8
	private static void _RequestPermissions_iOS() { }

	[IDTag(0)]
	// RVA: 0x162C4E4 Offset: 0x162C4E4 VA: 0x162C4E4
	private static void RequestPermissions_iOS(PermissionUtility.Permission permission) { }

	// RVA: 0x162C72C Offset: 0x162C72C VA: 0x162C72C
	private static void .cctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum Permission // TypeDefIndex: 14426
{

	// Fields
	public int value__; // 0x0
	public const PermissionUtility.Permission None = 0;
	public const PermissionUtility.Permission ReadExternalStorage = 1;
	public const PermissionUtility.Permission WriteExternalStorage = 2;
	public const PermissionUtility.Permission PhoneState = 3;
	public const PermissionUtility.Permission Microphone = 4;
	public const PermissionUtility.Permission BluetoothConnect = 5;
	public const PermissionUtility.Permission PostNotifications = 6;
	public const PermissionUtility.Permission Camera = 7;
	public const PermissionUtility.Permission Location_Foreground = 8;
	public const PermissionUtility.Permission ReadCalendar = 9;
	public const PermissionUtility.Permission WriteCalendar = 10;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnPermissionsResult : MulticastDelegate // TypeDefIndex: 14427
{

	// Methods

	// RVA: 0x162CAF4 Offset: 0x162CAF4 VA: 0x162CAF4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x162CC18 Offset: 0x162CC18 VA: 0x162CC18 Slot: 13
	public virtual void Invoke(Dictionary<int, bool> results);

	// RVA: 0x162CC2C Offset: 0x162CC2C VA: 0x162CC2C Slot: 14
	public virtual IAsyncResult BeginInvoke(Dictionary<int, bool> results, AsyncCallback callback, object object);

	// RVA: 0x162CC7C Offset: 0x162CC7C VA: 0x162CC7C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_0 // TypeDefIndex: 14428
{

	// Fields
	public int[] permissions; // 0x10
	public Action<bool> resultCallback; // 0x18

	// Methods

	// RVA: 0x162BFB0 Offset: 0x162BFB0 VA: 0x162BFB0
	public void .ctor() { }

	// RVA: 0x162CC88 Offset: 0x162CC88 VA: 0x162CC88
	internal void <CheckPermissions_iOS>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass11_1 // TypeDefIndex: 14429
{

	// Fields
	public bool result; // 0x10
	public PermissionUtility.<>c__DisplayClass11_0 CS$<>8__locals1; // 0x18

	// Methods

	// RVA: 0x162CE70 Offset: 0x162CE70 VA: 0x162CE70
	public void .ctor() { }

	// RVA: 0x162CE78 Offset: 0x162CE78 VA: 0x162CE78
	internal void <CheckPermissions_iOS>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 14430
{

	// Fields
	public Action callback; // 0x10

	// Methods

	// RVA: 0x162C2C8 Offset: 0x162C2C8 VA: 0x162C2C8
	public void .ctor() { }

	// RVA: 0x162CEAC Offset: 0x162CEAC VA: 0x162CEAC
	internal void <UpdatePermissions_iOS>b__0(PlatformUtility.LocalNotificationAuthorizationStatus status) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 14431
{

	// Fields
	public int[] permissions; // 0x10

	// Methods

	// RVA: 0x162C2D0 Offset: 0x162C2D0 VA: 0x162C2D0
	public void .ctor() { }

	// RVA: 0x162CFD0 Offset: 0x162CFD0 VA: 0x162CFD0
	internal void <RequestPermissions_iOS>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass18_0 // TypeDefIndex: 14432
{

	// Fields
	public PermissionUtility.Permission permission; // 0x10

	// Methods

	// RVA: 0x162C724 Offset: 0x162C724 VA: 0x162C724
	public void .ctor() { }

	// RVA: 0x162D044 Offset: 0x162D044 VA: 0x162D044
	internal void <RequestPermissions_iOS>b__0(bool result) { }
}
