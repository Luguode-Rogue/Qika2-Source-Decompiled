using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000056 RID: 86
	internal class ColorBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002F0 RID: 752 RVA: 0x0000D4D8 File Offset: 0x0000B6D8
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			Color value2 = (Color)value;
			writer.WriteColor(value2);
		}

		// Token: 0x060002F1 RID: 753 RVA: 0x0000D4F3 File Offset: 0x0000B6F3
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return reader.ReadColor();
		}

		// Token: 0x060002F2 RID: 754 RVA: 0x0000D500 File Offset: 0x0000B700
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 16;
		}
	}
}
