// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
public class WallpaperMgr : OpSysExt // TypeDefIndex: 32487
{

	// Fields
	private static WallpaperMgr _I; // 0x0

	// Properties
	public static WallpaperMgr I { get; }
	public virtual bool CanSetWallpaper { get; }

	// Methods

	// RVA: 0x5623A6C Offset: 0x5623A6C VA: 0x5623A6C
	protected void .ctor() { }

	// RVA: 0x5623A74 Offset: 0x5623A74 VA: 0x5623A74
	public static WallpaperMgr get_I() { }

	// RVA: 0x5623B44 Offset: 0x5623B44 VA: 0x5623B44 Slot: 4
	public virtual bool get_CanSetWallpaper() { }

	// RVA: 0x5623BA0 Offset: 0x5623BA0 VA: 0x5623BA0 Slot: 5
	public virtual string SetWallpaper(string resource, int target, Action<string, string> callback) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public static class Target // TypeDefIndex: 32486
{

	// Fields
	public const int HOMESCREEN = 1;
	public const int LOCKSCREEN = 2;
	public const int BOTH = 3;
}
