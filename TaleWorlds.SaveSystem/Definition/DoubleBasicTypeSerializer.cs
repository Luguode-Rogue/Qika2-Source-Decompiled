using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x0200004B RID: 75
	internal class DoubleBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002C4 RID: 708 RVA: 0x0000D14B File Offset: 0x0000B34B
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			writer.WriteDouble((double)value);
		}

		// Token: 0x060002C5 RID: 709 RVA: 0x0000D159 File Offset: 0x0000B359
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return reader.ReadDouble();
		}

		// Token: 0x060002C6 RID: 710 RVA: 0x0000D166 File Offset: 0x0000B366
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 8;
		}
	}
}
