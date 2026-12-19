// Dll : Assembly-CSharp.dll
// Namespace: COW.OpSysExt
public class MediaMgr : OpSysExt // TypeDefIndex: 32397
{

	// Fields
	private static MediaMgr _I; // 0x0
	protected MediaMgr.AlbumImageTexturePool _ImagePool; // 0x20
	private Dictionary<int, HashSet<MediaMgr.IObserver>> _Observers; // 0x28
	private OpSysExt.LongSeqPool<MediaMgr.SaveImageCall> _SaveImageCalls; // 0x30
	private OpSysExt.LongSeqPool<MediaMgr.SaveVideoCall> _SaveVideoCalls; // 0x38
	private OpSysExt.LongSeqPool<MediaMgr.IsMediaInAlbumCall> _IsMediaInAlbumCallbacks; // 0x40
	private OpSysExt.LongSeqPool<MediaMgr.QueryMediaInAlbumCall> _QueryMediaInAlbumCallbacks; // 0x48
	private OpSysExt.LongSeqPool<Action<string, byte[], string>> _LoadImageFromAlbumCallbacks; // 0x50
	private OpSysExt.LongSeqPool<MediaMgr.DeleteImagesCall> _DeleteImagesFromAlbumCallbacks; // 0x58

	// Properties
	public static MediaMgr I { get; }

	// Methods

	// RVA: 0x55EA46C Offset: 0x55EA46C VA: 0x55EA46C
	protected void .ctor() { }

	// RVA: 0x55EA6D8 Offset: 0x55EA6D8 VA: 0x55EA6D8 Slot: 4
	public virtual bool SavesMediaByDuplicating() { }

	// RVA: 0x55EA734 Offset: 0x55EA734 VA: 0x55EA734
	public static MediaMgr get_I() { }

	// RVA: 0x55EA80C Offset: 0x55EA80C VA: 0x55EA80C
	public bool IsAlbumImageTexturePoolExist() { }

	// RVA: 0x55EA874 Offset: 0x55EA874 VA: 0x55EA874
	public bool CreateAlbumImageTexturePool(int maxSize, int maxAge_S) { }

	// RVA: 0x55EAA90 Offset: 0x55EAA90 VA: 0x55EAA90
	public void DestroyAlbumImageTexturePool() { }

	// RVA: 0x55EAB0C Offset: 0x55EAB0C VA: 0x55EAB0C
	public bool ObtainAlbumImageTexture(string nativeIdentifier, Action<string, MediaMgr.IAlbumImageTexture, string> callback) { }

	// RVA: 0x55EAFC8 Offset: 0x55EAFC8 VA: 0x55EAFC8
	public void RegisterObserver(MediaMgr.MediaType mediaType, MediaMgr.IObserver observer) { }

	// RVA: 0x55EB194 Offset: 0x55EB194 VA: 0x55EB194
	public void UnregisterObserver(MediaMgr.MediaType mediaType, MediaMgr.IObserver observer) { }

	// RVA: 0x55EB2E4 Offset: 0x55EB2E4 VA: 0x55EB2E4
	public void SaveVideoToAlbum(string filePath, string title, string description, Action<string, string, string> callback) { }

	// RVA: 0x55EB458 Offset: 0x55EB458 VA: 0x55EB458 Slot: 5
	protected virtual void _SaveVideoToAlbum(long id, string filePath, string title, string description) { }

	// RVA: 0x55EB558 Offset: 0x55EB558 VA: 0x55EB558 Slot: 6
	protected virtual void OnSavedVideoToAlbum(long id, string nativeIdentifier, string error) { }

	[IDTag(0)]
	// RVA: 0x55EB7B8 Offset: 0x55EB7B8 VA: 0x55EB7B8
	public void SaveImageToAlbum(string filePath, string title, string description, Action<string, string, string> callback) { }

	[IDTag(1)]
	// RVA: 0x55EB93C Offset: 0x55EB93C VA: 0x55EB93C
	public void SaveImageToAlbum(byte[] imageData, string title, string description, Action<byte[], string, string> callback) { }

	[IDTag(0)]
	// RVA: 0x55EBAC4 Offset: 0x55EBAC4 VA: 0x55EBAC4 Slot: 7
	protected virtual void _SaveImageToAlbum(long id, string filePath, string title, string description) { }

	[IDTag(1)]
	// RVA: 0x55EBBA4 Offset: 0x55EBBA4 VA: 0x55EBBA4 Slot: 8
	protected virtual void _SaveImageToAlbum(long id, byte[] imageData, string title, string description) { }

	// RVA: 0x55EBC8C Offset: 0x55EBC8C VA: 0x55EBC8C Slot: 9
	protected virtual void OnSavedImageToAlbum(long id, string nativeIdentifier, string error) { }

	// RVA: 0x55EBFCC Offset: 0x55EBFCC VA: 0x55EBFCC
	public void IsImageInAlbum(string nativeIdentifier, Action<string, bool, string> callback) { }

	// RVA: 0x55EC0F8 Offset: 0x55EC0F8 VA: 0x55EC0F8
	public void IsMediaInAlbum(string nativeIdentifier, Action<string, bool, string> callback) { }

	// RVA: 0x55EC220 Offset: 0x55EC220 VA: 0x55EC220 Slot: 10
	protected virtual void _IsMediaInAlbum(long id, string nativeIdentifier) { }

	// RVA: 0x55EC2B4 Offset: 0x55EC2B4 VA: 0x55EC2B4 Slot: 11
	protected virtual void _IsImageInAlbum(long id, string nativeIdentifier) { }

	// RVA: 0x55EC370 Offset: 0x55EC370 VA: 0x55EC370
	protected void OnIsImageInAlbumResult(long id, string nativeIdentifier, bool exists, string error) { }

	// RVA: 0x55EC5E4 Offset: 0x55EC5E4 VA: 0x55EC5E4
	public void QueryMediaInAlbum(string[] nativeIdentifiers, Action<Dictionary<string, MediaMgr.MediaMetaData>, string> callback) { }

	// RVA: 0x55EC704 Offset: 0x55EC704 VA: 0x55EC704 Slot: 12
	protected virtual void _QueryMediaInAlbum(long id, string[] nativeIdentifiers) { }

	// RVA: 0x55EC7BC Offset: 0x55EC7BC VA: 0x55EC7BC
	protected void OnQueryMediaInAlbumResult(long id, MediaMgr.MediaMetaData[] mediaMetaData, string error) { }

	// RVA: 0x55EAED8 Offset: 0x55EAED8 VA: 0x55EAED8
	public void LoadImageFromAlbum(string nativeIdentifier, MediaMgr.LoadMediaOption option, Action<string, byte[], string> callback) { }

	// RVA: 0x55EC92C Offset: 0x55EC92C VA: 0x55EC92C Slot: 13
	protected virtual void _LoadImageFromAlbum(long id, string nativeIdentifier, MediaMgr.LoadMediaOption option) { }

	// RVA: 0x55EC9FC Offset: 0x55EC9FC VA: 0x55EC9FC
	protected void OnLoadedImageFromAlbum(long id, string nativeIdentifier, byte[] data, string error) { }

	// RVA: 0x55ECC58 Offset: 0x55ECC58 VA: 0x55ECC58
	public void DeleteImagesFromAlbum(string[] nativeIdentifiers, Action<Dictionary<string, bool>, string> callback) { }

	// RVA: 0x55ECDB0 Offset: 0x55ECDB0 VA: 0x55ECDB0 Slot: 14
	protected virtual void _DeleteImagesFromAlbum(long id, string[] nativeIdentifiers) { }

	// RVA: 0x55ECE80 Offset: 0x55ECE80 VA: 0x55ECE80 Slot: 15
	protected virtual void OnDeletedImagesFromAlbum(long id, bool[] success, string error) { }

	// RVA: 0x55ED1B8 Offset: 0x55ED1B8 VA: 0x55ED1B8 Slot: 16
	public virtual void CheckMediaAuthStatus(MediaMgr.MediaType mediaType, MediaMgr.MediaAccessType accessType, Action<MediaMgr.MediaType, MediaMgr.MediaAccessType, MediaMgr.MediaAuthStatus, string> callback) { }

	// RVA: 0x55ED2A8 Offset: 0x55ED2A8 VA: 0x55ED2A8 Slot: 17
	public virtual void RequestMediaAuth(MediaMgr.MediaType mediaType, MediaMgr.MediaAccessType accessType, Action<MediaMgr.MediaType, MediaMgr.MediaAccessType, MediaMgr.MediaAuthStatus, string> callback) { }

	// RVA: 0x55ED390 Offset: 0x55ED390 VA: 0x55ED390 Slot: 18
	public virtual void PromptToUpdateLimitedAuthMediaList(Action<bool, string[]> callback) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class MediaMetaData // TypeDefIndex: 32364
{

	// Fields
	public string NativeId; // 0x10
	public string FileName; // 0x18
	public long FileSize; // 0x20
	public long CreationTime; // 0x28
	public long LastModTime; // 0x30
	public string Mime; // 0x38
	public string Desc; // 0x40

	// Methods

	// RVA: 0x55ED550 Offset: 0x55ED550 VA: 0x55ED550
	public static bool IsValid(MediaMgr.MediaMetaData mediaMetaData) { }

	// RVA: 0x55ED5EC Offset: 0x55ED5EC VA: 0x55ED5EC
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class AlbumImageTexturePool : IDisposable // TypeDefIndex: 32367
{

	// Fields
	private Dictionary<string, MediaMgr.AlbumImageTexturePool.AlbumImageTexture> _Textures; // 0x10
	[CompilerGenerated]
	private int <MaxSize>k__BackingField; // 0x18
	[CompilerGenerated]
	private int <MaxAge_S>k__BackingField; // 0x1C

	// Properties
	public int MaxSize { get; set; }
	public int MaxAge_S { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x55ED5F4 Offset: 0x55ED5F4 VA: 0x55ED5F4
	public int get_MaxSize() { }

	[CompilerGenerated]
	// RVA: 0x55ED5FC Offset: 0x55ED5FC VA: 0x55ED5FC
	private void set_MaxSize(int value) { }

	[CompilerGenerated]
	// RVA: 0x55ED604 Offset: 0x55ED604 VA: 0x55ED604
	public int get_MaxAge_S() { }

	[CompilerGenerated]
	// RVA: 0x55ED60C Offset: 0x55ED60C VA: 0x55ED60C
	private void set_MaxAge_S(int value) { }

	// RVA: 0x55ED614 Offset: 0x55ED614 VA: 0x55ED614
	public void .ctor(int maxSize, int maxAgeInSeconds) { }

	// RVA: 0x55ED8E4 Offset: 0x55ED8E4 VA: 0x55ED8E4 Slot: 5
	protected virtual void Update() { }

	// RVA: 0x55EDF90 Offset: 0x55EDF90 VA: 0x55EDF90
	public MediaMgr.IAlbumImageTexture Obtain(string nativeIdentifier) { }

	// RVA: 0x55EE300 Offset: 0x55EE300 VA: 0x55EE300
	private void _Dispose(MediaMgr.AlbumImageTexturePool.AlbumImageTexture texture) { }

	// RVA: 0x55EE378 Offset: 0x55EE378 VA: 0x55EE378
	public void Cache(string nativeIdentifier, byte[] bytes) { }

	// RVA: 0x55EE7A8 Offset: 0x55EE7A8 VA: 0x55EE7A8 Slot: 4
	public void Dispose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
protected class AlbumImageTexture : MediaMgr.IAlbumImageTexture, IDisposable // TypeDefIndex: 32365
{

	// Fields
	private MediaMgr.AlbumImageTexturePool _Pool; // 0x10
	[CompilerGenerated]
	private string <NativeIdentifier>k__BackingField; // 0x18
	[CompilerGenerated]
	private Texture2D <Texture>k__BackingField; // 0x20
	public long Ticks_Dispose; // 0x28
	public int Refs; // 0x30

	// Properties
	public string NativeIdentifier { get; set; }
	public Texture2D Texture { get; set; }

	// Methods

	[CompilerGenerated]
	// RVA: 0x55EECDC Offset: 0x55EECDC VA: 0x55EECDC Slot: 4
	public string get_NativeIdentifier() { }

	[CompilerGenerated]
	// RVA: 0x55EECE4 Offset: 0x55EECE4 VA: 0x55EECE4
	private void set_NativeIdentifier(string value) { }

	[CompilerGenerated]
	// RVA: 0x55EECEC Offset: 0x55EECEC VA: 0x55EECEC Slot: 5
	public Texture2D get_Texture() { }

	[CompilerGenerated]
	// RVA: 0x55EECF4 Offset: 0x55EECF4 VA: 0x55EECF4
	private void set_Texture(Texture2D value) { }

	// RVA: 0x55EE640 Offset: 0x55EE640 VA: 0x55EE640
	public void .ctor(MediaMgr.AlbumImageTexturePool pool, string nativeIdentifier, byte[] bytes) { }

	// RVA: 0x55EE138 Offset: 0x55EE138 VA: 0x55EE138
	public void Obtain() { }

	// RVA: 0x55EECFC Offset: 0x55EECFC VA: 0x55EECFC Slot: 6
	public void Dispose() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
[Serializable]
private sealed class <>c // TypeDefIndex: 32366
{

	// Fields
	public static readonly MediaMgr.AlbumImageTexturePool.<>c <>9; // 0x0
	public static Func<KeyValuePair<string, MediaMgr.AlbumImageTexturePool.AlbumImageTexture>, bool> <>9__11_0; // 0x8
	public static Comparison<KeyValuePair<string, MediaMgr.AlbumImageTexturePool.AlbumImageTexture>> <>9__11_1; // 0x10

	// Methods

	// RVA: 0x55EEF84 Offset: 0x55EEF84 VA: 0x55EEF84
	private static void .cctor() { }

	// RVA: 0x55EEFE8 Offset: 0x55EEFE8 VA: 0x55EEFE8
	public void .ctor() { }

	// RVA: 0x55EEFF0 Offset: 0x55EEFF0 VA: 0x55EEFF0
	internal bool <Update>b__11_0(KeyValuePair<string, MediaMgr.AlbumImageTexturePool.AlbumImageTexture> p) { }

	// RVA: 0x55EF040 Offset: 0x55EF040 VA: 0x55EF040
	internal int <Update>b__11_1(KeyValuePair<string, MediaMgr.AlbumImageTexturePool.AlbumImageTexture> a, KeyValuePair<string, MediaMgr.AlbumImageTexturePool.AlbumImageTexture> b) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IAlbumImageTexture : IDisposable // TypeDefIndex: 32368
{

	// Properties
	public abstract string NativeIdentifier { get; }
	public abstract Texture2D Texture { get; }

	// Methods

	//  Slot: 0
	public abstract string get_NativeIdentifier();

	//  Slot: 1
	public abstract Texture2D get_Texture();
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public interface IObserver // TypeDefIndex: 32369
{

	// Methods

	//  Slot: 0
	public abstract void OnSavedMediaToAlbum(string filePath, string nativeIdentifier, string error);

	//  Slot: 1
	public abstract void OnSavedMediaToAlbum(byte[] imageData, string nativeIdentifier, string error);

	//  Slot: 2
	public abstract void OnIsMediaInAlbum(string nativeIdentifier, bool exists, string error);

	//  Slot: 3
	public abstract void OnQueryMediaInAlbum(Dictionary<string, MediaMgr.MediaMetaData> mediaMetaData, string error);

	//  Slot: 4
	public abstract void OnLoadedMediaFromAlbum(string nativeIdentifier, byte[] data, string error);

	//  Slot: 5
	public abstract void OnDeletedMediaFromAlbum(Dictionary<string, bool> result, string error);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class SaveImageCall // TypeDefIndex: 32370
{

	// Fields
	public byte[] ImageData; // 0x10
	public Action<byte[], string, string> Callback; // 0x18
	public PlatformUtility.TakenSreenshotMaskToken TakenSreenshotMaskToken; // 0x20
	public string FilePath; // 0x28
	public Action<string, string, string> FilePathCallback; // 0x30

	// Methods

	// RVA: 0x55EF0A0 Offset: 0x55EF0A0 VA: 0x55EF0A0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class SaveVideoCall // TypeDefIndex: 32371
{

	// Fields
	public string FilePath; // 0x10
	public string Title; // 0x18
	public string Description; // 0x20
	public Action<string, string, string> Callback; // 0x28

	// Methods

	// RVA: 0x55EF0A8 Offset: 0x55EF0A8 VA: 0x55EF0A8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class IsMediaInAlbumCall // TypeDefIndex: 32372
{

	// Fields
	public Action<string, bool, string> Callback; // 0x10
	public bool NotifyImageObservers; // 0x18

	// Methods

	// RVA: 0x55EF0B0 Offset: 0x55EF0B0 VA: 0x55EF0B0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class QueryMediaInAlbumCall // TypeDefIndex: 32373
{

	// Fields
	public string[] NativeIdentifiers; // 0x10
	public Action<Dictionary<string, MediaMgr.MediaMetaData>, string> Callback; // 0x18

	// Methods

	// RVA: 0x55EF0B8 Offset: 0x55EF0B8 VA: 0x55EF0B8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public class LoadMediaOption // TypeDefIndex: 32374
{

	// Fields
	public MediaMgr.MediaVersion Version; // 0x10

	// Methods

	// RVA: 0x55EF0C0 Offset: 0x55EF0C0 VA: 0x55EF0C0
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class DeleteImagesCall // TypeDefIndex: 32375
{

	// Fields
	public string[] NativeIdentifiers; // 0x10
	public Action<Dictionary<string, bool>, string> Callback; // 0x18
	public PlatformUtility.TakenSreenshotMaskToken TakenSreenshotMaskToken; // 0x20

	// Methods

	// RVA: 0x55EF0C8 Offset: 0x55EF0C8 VA: 0x55EF0C8
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MediaType // TypeDefIndex: 32376
{

	// Fields
	public int value__; // 0x0
	public const MediaMgr.MediaType Image = 0;
	public const MediaMgr.MediaType Video = 1;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MediaAccessType // TypeDefIndex: 32377
{

	// Fields
	public int value__; // 0x0
	public const MediaMgr.MediaAccessType Save = 0;
	public const MediaMgr.MediaAccessType Load = 1;
	public const MediaMgr.MediaAccessType Delete = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MediaAuthStatus // TypeDefIndex: 32378
{

	// Fields
	public int value__; // 0x0
	public const MediaMgr.MediaAuthStatus NotDetermined = 0;
	public const MediaMgr.MediaAuthStatus Restricted = 1;
	public const MediaMgr.MediaAuthStatus Denied = 2;
	public const MediaMgr.MediaAuthStatus Authorized = 3;
	public const MediaMgr.MediaAuthStatus Limited = 4;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public enum MediaVersion // TypeDefIndex: 32379
{

	// Fields
	public int value__; // 0x0
	public const MediaMgr.MediaVersion Current = 0;
	public const MediaMgr.MediaVersion Unadjusted = 1;
	public const MediaMgr.MediaVersion Original = 2;
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class Impl_iOS : MediaMgr // TypeDefIndex: 32394
{

	// Fields
	private static MediaMgr.Impl_iOS.MediaAuthStatusCallback _ObjC_MediaAuthStatusCallback; // 0x0
	private static OpSysExt.LongSeqPool<Action<MediaMgr.MediaType, MediaMgr.MediaAccessType, MediaMgr.MediaAuthStatus, string>> _MediaAuthStatusCallbacks; // 0x8
	private static MediaMgr.Impl_iOS.PromptToUpdateLimitedAuthMediaListCallback _ObjC_PromptToUpdateLimitedAuthMediaListCallback; // 0x10
	private static OpSysExt.LongSeqPool<Action<bool, string[]>> _PromptToUpdateLimitedAuthMediaListCallbacks; // 0x18
	private static MediaMgr.Impl_iOS.SaveImageToAlbumCallback _ObjC_SaveImageToAlbum_Callback; // 0x20
	private static MediaMgr.Impl_iOS.SaveVideoToAlbumCallback _ObjC_SaveVideoToAlbum_Callback; // 0x28
	private static MediaMgr.Impl_iOS.LoadImageFromAlbumCallback _ObjC_LoadImageFromAlbum_Callback; // 0x30
	private static MediaMgr.Impl_iOS.QueryImagesInAlbumCallback _ObjC_QueryImagesInAlbum_Callback; // 0x38
	private static MediaMgr.Impl_iOS.DeleteImagesFromAlbumCallback _ObjC_DeleteImagesFromAlbum_Callback; // 0x40
	private const string FUNC_PREFIX = "OpSysExt_Media_";
	private static Dictionary<long, GCHandle> _SaveImageBytes; // 0x48

	// Methods

	// RVA: 0x55F0704 Offset: 0x55F0704 VA: 0x55F0704 Slot: 4
	public override bool SavesMediaByDuplicating() { }

	// RVA: 0x55F0764 Offset: 0x55F0764 VA: 0x55F0764
	private static extern void _ObjC_SetCallback_MediaAuthStatus(IntPtr funcPtr) { }

	// RVA: 0x55F0768 Offset: 0x55F0768 VA: 0x55F0768
	private static extern void _ObjC_CheckMediaAuthStatus(long id, int mediaType, int accessType) { }

	// RVA: 0x55F076C Offset: 0x55F076C VA: 0x55F076C
	private static extern void _ObjC_RequestMediaAuth(long id, int mediaType, int accessType) { }

	// RVA: 0x55F0770 Offset: 0x55F0770 VA: 0x55F0770 Slot: 16
	public override void CheckMediaAuthStatus(MediaMgr.MediaType mediaType, MediaMgr.MediaAccessType accessType, Action<MediaMgr.MediaType, MediaMgr.MediaAccessType, MediaMgr.MediaAuthStatus, string> callback) { }

	// RVA: 0x55F0A80 Offset: 0x55F0A80 VA: 0x55F0A80 Slot: 17
	public override void RequestMediaAuth(MediaMgr.MediaType mediaType, MediaMgr.MediaAccessType accessType, Action<MediaMgr.MediaType, MediaMgr.MediaAccessType, MediaMgr.MediaAuthStatus, string> callback) { }

	[MonoPInvokeCallback]
	// RVA: 0x55EF158 Offset: 0x55EF158 VA: 0x55EF158
	private static void _ObjC_OnMediaAuthStatus(long id, int mediaType, int accessType, int status, string error) { }

	// RVA: 0x55F0CF4 Offset: 0x55F0CF4 VA: 0x55F0CF4
	private static extern void _ObjC_SetCallback_PromptToUpdateLimitedAuthMediaList(IntPtr funcPtr) { }

	// RVA: 0x55F0CF8 Offset: 0x55F0CF8 VA: 0x55F0CF8
	private static extern void _ObjC_PromptToUpdateLimitedAuthMediaList(long id) { }

	// RVA: 0x55F0CFC Offset: 0x55F0CFC VA: 0x55F0CFC Slot: 18
	public override void PromptToUpdateLimitedAuthMediaList(Action<bool, string[]> callback) { }

	[MonoPInvokeCallback]
	// RVA: 0x55EF3D0 Offset: 0x55EF3D0 VA: 0x55EF3D0
	private static void _ObjC_OnPromptToUpdateLimitedAuthMediaList(long id, bool success, string[] mediaList, int mediaListCount) { }

	// RVA: 0x55F0FF0 Offset: 0x55F0FF0 VA: 0x55F0FF0
	private static extern void _ObjC_SetCallback_SaveImageToAlbum(IntPtr funcPtr) { }

	// RVA: 0x55F0FF4 Offset: 0x55F0FF4 VA: 0x55F0FF4
	private static extern void _ObjC_SetCallback_LoadImageFromAlbum(IntPtr funcPtr) { }

	// RVA: 0x55F0FF8 Offset: 0x55F0FF8 VA: 0x55F0FF8
	private static extern void _ObjC_SetCallback_QueryImagesInAlbum(IntPtr funcPtr) { }

	// RVA: 0x55F0FFC Offset: 0x55F0FFC VA: 0x55F0FFC
	private static extern void _ObjC_SetCallback_DeleteImagesFromAlbum(IntPtr funcPtr) { }

	// RVA: 0x55F1000 Offset: 0x55F1000 VA: 0x55F1000
	private static extern void _ObjC_SaveImageToAlbum(long id, IntPtr data, int length) { }

	// RVA: 0x55F1004 Offset: 0x55F1004 VA: 0x55F1004
	private static extern void _ObjC_SaveImageFileToAlbum(long id, string filePath) { }

	// RVA: 0x55F103C Offset: 0x55F103C VA: 0x55F103C
	private static extern void _ObjC_SetCallback_SaveVideoToAlbum(IntPtr funcPtr) { }

	// RVA: 0x55F1040 Offset: 0x55F1040 VA: 0x55F1040
	private static extern void _ObjC_SaveVideoFileToAlbum(long id, string filePath) { }

	// RVA: 0x55F1078 Offset: 0x55F1078 VA: 0x55F1078
	private static extern int _ObjC_IsImageInAlbum(string nativeIdentifier) { }

	// RVA: 0x55F10AC Offset: 0x55F10AC VA: 0x55F10AC
	private static extern int _ObjC_IsMediaInAlbum(string nativeIdentifier) { }

	// RVA: 0x55F10E0 Offset: 0x55F10E0 VA: 0x55F10E0
	private static extern void _ObjC_QueryImagesInAlbum(long id, string[] nativeIdentifiers, int nativeIdentifiersCount) { }

	// RVA: 0x55F11A0 Offset: 0x55F11A0 VA: 0x55F11A0
	private static extern int _ObjC_LoadImageFromAlbum(long id, string nativeIdentifier, int version) { }

	// RVA: 0x55F11F4 Offset: 0x55F11F4 VA: 0x55F11F4
	private static extern int _ObjC_CancelImageRequest(int imageRequestId) { }

	// RVA: 0x55F11F8 Offset: 0x55F11F8 VA: 0x55F11F8
	private static extern void _ObjC_DeleteImagesFromAlbum(long id, string[] nativeIdentifiers, int nativeIdentifiersCount) { }

	[IDTag(0)]
	// RVA: 0x55F12B8 Offset: 0x55F12B8 VA: 0x55F12B8 Slot: 8
	protected override void _SaveImageToAlbum(long id, byte[] imageData, string title, string description) { }

	[IDTag(1)]
	// RVA: 0x55F166C Offset: 0x55F166C VA: 0x55F166C Slot: 7
	protected override void _SaveImageToAlbum(long id, string filePath, string title, string description) { }

	// RVA: 0x55F18B0 Offset: 0x55F18B0 VA: 0x55F18B0 Slot: 5
	protected override void _SaveVideoToAlbum(long id, string filePath, string title, string description) { }

	[MonoPInvokeCallback]
	// RVA: 0x55EF5B4 Offset: 0x55EF5B4 VA: 0x55EF5B4
	private static void _ObjC_OnSaveVideoToAlbum(long id, string nativeIdentifier, string error) { }

	// RVA: 0x55F1BA0 Offset: 0x55F1BA0 VA: 0x55F1BA0 Slot: 11
	protected override void _IsImageInAlbum(long id, string nativeIdentifier) { }

	// RVA: 0x55F1CE4 Offset: 0x55F1CE4 VA: 0x55F1CE4 Slot: 10
	protected override void _IsMediaInAlbum(long id, string nativeIdentifier) { }

	// RVA: 0x55F1E18 Offset: 0x55F1E18 VA: 0x55F1E18 Slot: 12
	protected override void _QueryMediaInAlbum(long id, string[] nativeIdentifiers) { }

	// RVA: 0x55F20DC Offset: 0x55F20DC VA: 0x55F20DC Slot: 13
	protected override void _LoadImageFromAlbum(long id, string nativeIdentifier, MediaMgr.LoadMediaOption option) { }

	// RVA: 0x55F23E0 Offset: 0x55F23E0 VA: 0x55F23E0 Slot: 14
	protected override void _DeleteImagesFromAlbum(long id, string[] nativeIdentifiers) { }

	[MonoPInvokeCallback]
	// RVA: 0x55EF7A8 Offset: 0x55EF7A8 VA: 0x55EF7A8
	private static void _ObjC_OnSaveImageToAlbum(long id, string nativeIdentifier, string error) { }

	[MonoPInvokeCallback]
	// RVA: 0x55EFA58 Offset: 0x55EFA58 VA: 0x55EFA58
	private static void _ObjC_OnLoadImageFromAlbum(long id, string nativeIdentifier, IntPtr data, int length, string error) { }

	[MonoPInvokeCallback]
	// RVA: 0x55F0084 Offset: 0x55F0084 VA: 0x55F0084
	private static void _ObjC_OnQueryImagesInAlbum(long id, string error, int mediaMetaDataLength, string[] fileNames, long[] fileSizes, long[] creationTimes, long[] lastModTimes, string[] mimes) { }

	[MonoPInvokeCallback]
	// RVA: 0x55F04EC Offset: 0x55F04EC VA: 0x55F04EC
	private static void _ObjC_OnDeleteImagesFromAlbum(long id, string error, int length, int result) { }

	// RVA: 0x55F26C4 Offset: 0x55F26C4 VA: 0x55F26C4
	public void .ctor() { }

	// RVA: 0x55F26CC Offset: 0x55F26CC VA: 0x55F26CC
	private static void .cctor() { }

	// RVA: 0x55F2810 Offset: 0x55F2810 VA: 0x55F2810
	public bool <>iFixBaseProxy_SavesMediaByDuplicating() { }

	// RVA: 0x55F2818 Offset: 0x55F2818 VA: 0x55F2818
	public void <>iFixBaseProxy_CheckMediaAuthStatus(MediaMgr.MediaType P0, MediaMgr.MediaAccessType P1, Action<MediaMgr.MediaType, MediaMgr.MediaAccessType, MediaMgr.MediaAuthStatus, string> P2) { }

	// RVA: 0x55F2820 Offset: 0x55F2820 VA: 0x55F2820
	public void <>iFixBaseProxy_RequestMediaAuth(MediaMgr.MediaType P0, MediaMgr.MediaAccessType P1, Action<MediaMgr.MediaType, MediaMgr.MediaAccessType, MediaMgr.MediaAuthStatus, string> P2) { }

	// RVA: 0x55F2828 Offset: 0x55F2828 VA: 0x55F2828
	public void <>iFixBaseProxy_PromptToUpdateLimitedAuthMediaList(Action<bool, string[]> P0) { }

	// RVA: 0x55F2830 Offset: 0x55F2830 VA: 0x55F2830
	public void <>iFixBaseProxy__SaveImageToAlbum(long P0, byte[] P1, string P2, string P3) { }

	// RVA: 0x55F2838 Offset: 0x55F2838 VA: 0x55F2838
	public void <>iFixBaseProxy__SaveImageToAlbum(long P0, string P1, string P2, string P3) { }

	// RVA: 0x55F2840 Offset: 0x55F2840 VA: 0x55F2840
	public void <>iFixBaseProxy__SaveVideoToAlbum(long P0, string P1, string P2, string P3) { }

	// RVA: 0x55F2848 Offset: 0x55F2848 VA: 0x55F2848
	public void <>iFixBaseProxy__IsImageInAlbum(long P0, string P1) { }

	// RVA: 0x55F2850 Offset: 0x55F2850 VA: 0x55F2850
	public void <>iFixBaseProxy__IsMediaInAlbum(long P0, string P1) { }

	// RVA: 0x55F2858 Offset: 0x55F2858 VA: 0x55F2858
	public void <>iFixBaseProxy__QueryMediaInAlbum(long P0, string[] P1) { }

	// RVA: 0x55F2860 Offset: 0x55F2860 VA: 0x55F2860
	public void <>iFixBaseProxy__LoadImageFromAlbum(long P0, string P1, MediaMgr.LoadMediaOption P2) { }

	// RVA: 0x55F2868 Offset: 0x55F2868 VA: 0x55F2868
	public void <>iFixBaseProxy__DeleteImagesFromAlbum(long P0, string[] P1) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
public sealed class MediaAuthStatusCallback : MulticastDelegate // TypeDefIndex: 32380
{

	// Methods

	// RVA: 0x55F09DC Offset: 0x55F09DC VA: 0x55F09DC
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x55F2978 Offset: 0x55F2978 VA: 0x55F2978 Slot: 13
	public virtual void Invoke(long id, int mediatype, int accessType, int status, string error);

	// RVA: 0x55F298C Offset: 0x55F298C VA: 0x55F298C Slot: 14
	public virtual IAsyncResult BeginInvoke(long id, int mediatype, int accessType, int status, string error, AsyncCallback callback, object object);

	// RVA: 0x55F2AA0 Offset: 0x55F2AA0 VA: 0x55F2AA0 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
public sealed class PromptToUpdateLimitedAuthMediaListCallback : MulticastDelegate // TypeDefIndex: 32381
{

	// Methods

	// RVA: 0x55F0F44 Offset: 0x55F0F44 VA: 0x55F0F44
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x55F2C40 Offset: 0x55F2C40 VA: 0x55F2C40 Slot: 13
	public virtual void Invoke(long id, bool success, string[] mediaList, int mediaListCount);

	// RVA: 0x55F2C54 Offset: 0x55F2C54 VA: 0x55F2C54 Slot: 14
	public virtual IAsyncResult BeginInvoke(long id, bool success, string[] mediaList, int mediaListCount, AsyncCallback callback, object object);

	// RVA: 0x55F2D6C Offset: 0x55F2D6C VA: 0x55F2D6C Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
public sealed class SaveImageToAlbumCallback : MulticastDelegate // TypeDefIndex: 32382
{

	// Methods

	// RVA: 0x55F15C8 Offset: 0x55F15C8 VA: 0x55F15C8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x55F2E5C Offset: 0x55F2E5C VA: 0x55F2E5C Slot: 13
	public virtual void Invoke(long id, string nativeIdentifier, string error);

	// RVA: 0x55F2E70 Offset: 0x55F2E70 VA: 0x55F2E70 Slot: 14
	public virtual IAsyncResult BeginInvoke(long id, string nativeIdentifier, string error, AsyncCallback callback, object object);

	// RVA: 0x55F2F40 Offset: 0x55F2F40 VA: 0x55F2F40 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
public sealed class SaveVideoToAlbumCallback : MulticastDelegate // TypeDefIndex: 32383
{

	// Methods

	// RVA: 0x55F1AF4 Offset: 0x55F1AF4 VA: 0x55F1AF4
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x55F3030 Offset: 0x55F3030 VA: 0x55F3030 Slot: 13
	public virtual void Invoke(long id, string nativeIdentifier, string error);

	// RVA: 0x55F3044 Offset: 0x55F3044 VA: 0x55F3044 Slot: 14
	public virtual IAsyncResult BeginInvoke(long id, string nativeIdentifier, string error, AsyncCallback callback, object object);

	// RVA: 0x55F3114 Offset: 0x55F3114 VA: 0x55F3114 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
public sealed class LoadImageFromAlbumCallback : MulticastDelegate // TypeDefIndex: 32384
{

	// Methods

	// RVA: 0x55F233C Offset: 0x55F233C VA: 0x55F233C
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x55F323C Offset: 0x55F323C VA: 0x55F323C Slot: 13
	public virtual void Invoke(long id, string nativeIdentifier, IntPtr data, int length, string error);

	// RVA: 0x55F3250 Offset: 0x55F3250 VA: 0x55F3250 Slot: 14
	public virtual IAsyncResult BeginInvoke(long id, string nativeIdentifier, IntPtr data, int length, string error, AsyncCallback callback, object object);

	// RVA: 0x55F3370 Offset: 0x55F3370 VA: 0x55F3370 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
public sealed class QueryImagesInAlbumCallback : MulticastDelegate // TypeDefIndex: 32385
{

	// Methods

	// RVA: 0x55F2038 Offset: 0x55F2038 VA: 0x55F2038
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x55F3654 Offset: 0x55F3654 VA: 0x55F3654 Slot: 13
	public virtual void Invoke(long id, string error, int mediaMetaDataLength, string[] fileNames, long[] fileSizes, long[] creationTimes, long[] lastModTimes, string[] mimes);

	// RVA: 0x55F3670 Offset: 0x55F3670 VA: 0x55F3670 Slot: 14
	public virtual IAsyncResult BeginInvoke(long id, string error, int mediaMetaDataLength, string[] fileNames, long[] fileSizes, long[] creationTimes, long[] lastModTimes, string[] mimes, AsyncCallback callback, object object);

	// RVA: 0x55F3788 Offset: 0x55F3788 VA: 0x55F3788 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[UnmanagedFunctionPointer]
public sealed class DeleteImagesFromAlbumCallback : MulticastDelegate // TypeDefIndex: 32386
{

	// Methods

	// RVA: 0x55F2600 Offset: 0x55F2600 VA: 0x55F2600
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x55F3880 Offset: 0x55F3880 VA: 0x55F3880 Slot: 13
	public virtual void Invoke(long id, string error, int length, int result);

	// RVA: 0x55F3894 Offset: 0x55F3894 VA: 0x55F3894 Slot: 14
	public virtual IAsyncResult BeginInvoke(long id, string error, int length, int result, AsyncCallback callback, object object);

	// RVA: 0x55F3994 Offset: 0x55F3994 VA: 0x55F3994 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass16_0 // TypeDefIndex: 32387
{

	// Fields
	public long id; // 0x10
	public bool success; // 0x18
	public string[] mediaList; // 0x20

	// Methods

	// RVA: 0x55F0FE8 Offset: 0x55F0FE8 VA: 0x55F0FE8
	public void .ctor() { }

	// RVA: 0x55F39A0 Offset: 0x55F39A0 VA: 0x55F39A0
	internal void <_ObjC_OnPromptToUpdateLimitedAuthMediaList>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass46_0 // TypeDefIndex: 32388
{

	// Fields
	public long id; // 0x10
	public string nativeIdentifier; // 0x18
	public string error; // 0x20

	// Methods

	// RVA: 0x55F1B98 Offset: 0x55F1B98 VA: 0x55F1B98
	public void .ctor() { }

	// RVA: 0x55F3A84 Offset: 0x55F3A84 VA: 0x55F3A84
	internal void <_ObjC_OnSaveVideoToAlbum>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass52_0 // TypeDefIndex: 32389
{

	// Fields
	public long id; // 0x10
	public string nativeIdentifier; // 0x18
	public string error; // 0x20

	// Methods

	// RVA: 0x55F26A4 Offset: 0x55F26A4 VA: 0x55F26A4
	public void .ctor() { }

	// RVA: 0x55F3AE8 Offset: 0x55F3AE8 VA: 0x55F3AE8
	internal void <_ObjC_OnSaveImageToAlbum>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass53_0 // TypeDefIndex: 32390
{

	// Fields
	public long id; // 0x10
	public string nativeIdentifier; // 0x18
	public byte[] managedData; // 0x20
	public string error; // 0x28

	// Methods

	// RVA: 0x55F26AC Offset: 0x55F26AC VA: 0x55F26AC
	public void .ctor() { }

	// RVA: 0x55F3B4C Offset: 0x55F3B4C VA: 0x55F3B4C
	internal void <_ObjC_OnLoadImageFromAlbum>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass54_0 // TypeDefIndex: 32391
{

	// Fields
	public long id; // 0x10
	public string error; // 0x18
	public MediaMgr.MediaMetaData[] mediaMetaData; // 0x20

	// Methods

	// RVA: 0x55F26B4 Offset: 0x55F26B4 VA: 0x55F26B4
	public void .ctor() { }

	// RVA: 0x55F3B84 Offset: 0x55F3B84 VA: 0x55F3B84
	internal void <_ObjC_OnQueryImagesInAlbum>b__0() { }

	// RVA: 0x55F3BBC Offset: 0x55F3BBC VA: 0x55F3BBC
	internal void <_ObjC_OnQueryImagesInAlbum>b__1() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass55_0 // TypeDefIndex: 32392
{

	// Fields
	public long id; // 0x10
	public bool[] results; // 0x18
	public string error; // 0x20

	// Methods

	// RVA: 0x55F26BC Offset: 0x55F26BC VA: 0x55F26BC
	public void .ctor() { }

	// RVA: 0x55F3BF4 Offset: 0x55F3BF4 VA: 0x55F3BF4
	internal void <_ObjC_OnDeleteImagesFromAlbum>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass9_0 // TypeDefIndex: 32393
{

	// Fields
	public long id; // 0x10
	public int mediaType; // 0x18
	public int accessType; // 0x1C
	public int status; // 0x20
	public string error; // 0x28

	// Methods

	// RVA: 0x55F0CEC Offset: 0x55F0CEC VA: 0x55F0CEC
	public void .ctor() { }

	// RVA: 0x55F3C5C Offset: 0x55F3C5C VA: 0x55F3C5C
	internal void <_ObjC_OnMediaAuthStatus>b__0() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass12_0 // TypeDefIndex: 32395
{

	// Fields
	public Action<string, MediaMgr.IAlbumImageTexture, string> callback; // 0x10
	public MediaMgr <>4__this; // 0x18

	// Methods

	// RVA: 0x55F3D44 Offset: 0x55F3D44 VA: 0x55F3D44
	public void .ctor() { }

	// RVA: 0x55F3D4C Offset: 0x55F3D4C VA: 0x55F3D4C
	internal void <ObtainAlbumImageTexture>b__0(string id, byte[] bytes, string error) { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
[CompilerGenerated]
private sealed class <>c__DisplayClass40_0 // TypeDefIndex: 32396
{

	// Fields
	public MediaMgr <>4__this; // 0x10
	public long id; // 0x18
	public MediaMgr.MediaMetaData[] mediaMetaData; // 0x20
	public string error; // 0x28

	// Methods

	// RVA: 0x55F41A4 Offset: 0x55F41A4 VA: 0x55F41A4
	public void .ctor() { }

	// RVA: 0x55F41AC Offset: 0x55F41AC VA: 0x55F41AC
	internal void <OnQueryMediaInAlbumResult>b__0() { }
}
