using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x0200004A RID: 74
	internal class FloatBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002C0 RID: 704 RVA: 0x0000D125 File Offset: 0x0000B325
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			writer.WriteFloat((float)value);
		}

		// Token: 0x060002C1 RID: 705 RVA: 0x0000D133 File Offset: 0x0000B333
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return reader.ReadFloat();
		}

		// Token: 0x060002C2 RID: 706 RVA: 0x0000D140 File Offset: 0x0000B340
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 4;
		}
	}
}
