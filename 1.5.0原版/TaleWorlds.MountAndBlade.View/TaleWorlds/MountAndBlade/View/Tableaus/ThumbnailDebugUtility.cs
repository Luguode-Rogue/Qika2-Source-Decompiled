using System;
using System.Text;
using TaleWorlds.Library;

namespace TaleWorlds.MountAndBlade.View.Tableaus
{
	// Token: 0x02000039 RID: 57
	internal static class ThumbnailDebugUtility
	{
		// Token: 0x06000216 RID: 534 RVA: 0x0000EC08 File Offset: 0x0000CE08
		internal static string CreateDebugIdFrom(string renderId, string typeId, string additionalInfo = "")
		{
			string value = Common.CreateNanoIdFrom(renderId);
			StringBuilder stringBuilder = new StringBuilder();
			stringBuilder.Append("uit");
			stringBuilder.Append('_');
			stringBuilder.Append(typeId);
			stringBuilder.Append('_');
			stringBuilder.Append(value);
			stringBuilder.Append('_');
			stringBuilder.Append(additionalInfo);
			string text = stringBuilder.ToString();
			if (text.Length > 127)
			{
				text = text.Substring(0, 127);
			}
			return text;
		}
	}
}
