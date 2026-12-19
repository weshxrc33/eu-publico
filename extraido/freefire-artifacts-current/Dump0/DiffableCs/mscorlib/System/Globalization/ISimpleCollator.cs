// Dll : mscorlib.dll
// Namespace: System.Globalization
internal interface ISimpleCollator // TypeDefIndex: 41264
{

	// Methods

	//  Slot: 0
	public abstract SortKey GetSortKey(string source, CompareOptions options);

	//  Slot: 1
	public abstract int Compare(string s1, int idx1, int len1, string s2, int idx2, int len2, CompareOptions options);

	//  Slot: 2
	public abstract bool IsPrefix(string src, string target, CompareOptions opt);

	//  Slot: 3
	public abstract bool IsSuffix(string src, string target, CompareOptions opt);

	//  Slot: 4
	public abstract int IndexOf(string s, string target, int start, int length, CompareOptions opt);

	//  Slot: 5
	public abstract int LastIndexOf(string s, string target, int start, int length, CompareOptions opt);
}
