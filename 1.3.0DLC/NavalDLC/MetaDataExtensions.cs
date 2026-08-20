using System;
using TaleWorlds.SaveSystem;

namespace NavalDLC
{
	// Token: 0x0200001A RID: 26
	public static class MetaDataExtensions
	{
		// Token: 0x06000116 RID: 278 RVA: 0x000082A0 File Offset: 0x000064A0
		public static bool HasNavalDLC(this MetaData metaData)
		{
			bool result = false;
			string text;
			if (metaData != null && metaData.TryGetValue("Modules", out text))
			{
				string[] array = text.Split(new char[]
				{
					';'
				});
				for (int i = 0; i < array.Length; i++)
				{
					if (string.Equals(array[i], "NavalDLC", StringComparison.OrdinalIgnoreCase))
					{
						result = true;
						break;
					}
				}
			}
			return result;
		}
	}
}
