// Dll : Assembly-CSharp.dll
// Namespace: COW.Graphics
public class MipmapStreamingTextureCenter : TSingleton<MipmapStreamingTextureCenter> // TypeDefIndex: 32597
{

	// Fields
	private const int MAX_ACTIVE_COUNT = 1;
	private int m_CurSceneIt; // 0x10
	private Dictionary<string, Texture2D> m_Path2Texture2D; // 0x18
	private List<MipmapStreamingTextureCenter.ResourceRequestWrapper> m_ActiveRequests; // 0x20
	private LinkedList<MipmapStreamingTextureCenter.ResourceRequestWrapper> m_PendingRequest; // 0x28
	private float m_MaxMegaByte; // 0x30
	private float m_MinMegaByte; // 0x34

	// Methods

	// RVA: 0x5671AA4 Offset: 0x5671AA4 VA: 0x5671AA4
	public void LoadTextureAsync(string resPath, MipmapStreamingTextureCenter.OnTextureLoaded onTexLoaded) { }

	// RVA: 0x5672084 Offset: 0x5672084 VA: 0x5672084
	public void UnloadTexture(string texPath, Texture2D tex, bool remove = true) { }

	// RVA: 0x567001C Offset: 0x567001C VA: 0x567001C
	public void Process() { }

	// RVA: 0x5670F10 Offset: 0x5670F10 VA: 0x5670F10
	public void OnSceneDestroy() { }

	// RVA: 0x567271C Offset: 0x567271C VA: 0x567271C
	public void RegisterTexture(string texPath, Texture2D tex) { }

	// RVA: 0x56725C4 Offset: 0x56725C4 VA: 0x56725C4
	private int RefreshMemory() { }

	// RVA: 0x5672558 Offset: 0x5672558 VA: 0x5672558
	private void InnerUnloadTexAsset(Texture2D tex) { }

	// RVA: 0x56727D8 Offset: 0x56727D8 VA: 0x56727D8
	private ResourceRequest InnerLoadTexAsset(string path) { }

	// RVA: 0x5672844 Offset: 0x5672844 VA: 0x5672844
	public void .ctor() { }
}

// Dll : Assembly-CSharp.dll
// Namespace: 
public sealed class OnTextureLoaded : MulticastDelegate // TypeDefIndex: 32595
{

	// Methods

	// RVA: 0x56719E8 Offset: 0x56719E8 VA: 0x56719E8
	public void .ctor(object object, IntPtr method) { }

	// RVA: 0x5672A34 Offset: 0x5672A34 VA: 0x5672A34 Slot: 13
	public virtual void Invoke(string path, Texture2D tex);

	// RVA: 0x5672A48 Offset: 0x5672A48 VA: 0x5672A48 Slot: 14
	public virtual IAsyncResult BeginInvoke(string path, Texture2D tex, AsyncCallback callback, object object);

	// RVA: 0x5672AA4 Offset: 0x5672AA4 VA: 0x5672AA4 Slot: 15
	public virtual void EndInvoke(IAsyncResult result);
}

// Dll : Assembly-CSharp.dll
// Namespace: 
private class ResourceRequestWrapper // TypeDefIndex: 32596
{

	// Fields
	public ResourceRequest m_ResourceRequest; // 0x10
	public string m_TexPath; // 0x18
	public int m_SceneIt; // 0x20
	public MipmapStreamingTextureCenter.OnTextureLoaded m_OnTexLoaded; // 0x28

	// Methods

	// RVA: 0x56724EC Offset: 0x56724EC VA: 0x56724EC
	public void .ctor() { }
}
