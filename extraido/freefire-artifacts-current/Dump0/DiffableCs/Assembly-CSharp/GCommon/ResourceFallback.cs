// Dll : Assembly-CSharp.dll
// Namespace: GCommon
public class ResourceFallback // TypeDefIndex: 38969
{

	// Fields
	private ResourceID m_Result; // 0x10
	private List<uint> m_ResIdList; // 0x18
	private int m_CurCheckIdx; // 0x20
	private uint m_AsyncTicket; // 0x24
	private Action<uint, bool, Object> m_AsyncCallback; // 0x28
	private static StringBuilder m_StringBuilder; // 0x0

	// Methods

	// RVA: 0x71A4ABC Offset: 0x71A4ABC VA: 0x71A4ABC
	private void .ctor() { }

	// RVA: 0x71A4AC4 Offset: 0x71A4AC4 VA: 0x71A4AC4
	public static ResourceFallback Create(ResourceID resId1, ResourceID resId2, ResourceID[] resIds) { }

	// RVA: 0x71A4C68 Offset: 0x71A4C68 VA: 0x71A4C68
	public static ResourceFallback CreateWithDefault(ResourceID resId1, ResourceID resId2) { }

	// RVA: 0x71A5030 Offset: 0x71A5030 VA: 0x71A5030
	public ResourceID GetResult() { }

	// RVA: 0x71A4E98 Offset: 0x71A4E98 VA: 0x71A4E98
	private void CheckCurResAsync() { }

	// RVA: 0x71A52A4 Offset: 0x71A52A4 VA: 0x71A52A4
	private void CheckCurResAsyncCallback(uint ticket, bool succ, Object inst) { }

	// RVA: 0x71A50F0 Offset: 0x71A50F0 VA: 0x71A50F0
	private void CheckCurResSync() { }

	// RVA: 0x71A53BC Offset: 0x71A53BC VA: 0x71A53BC
	public static ResourceID GetLocalizedResourceID(string resourceStr, bool needGender) { }

	// RVA: 0x71A56B0 Offset: 0x71A56B0 VA: 0x71A56B0
	private static string GetGenderStr() { }

	// RVA: 0x71A57C0 Offset: 0x71A57C0 VA: 0x71A57C0
	private static ResourceID GetRsourceByLangGender(string resourceStr, string lang, string gender) { }

	// RVA: 0x71A5AB0 Offset: 0x71A5AB0 VA: 0x71A5AB0
	private static void .cctor() { }
}
