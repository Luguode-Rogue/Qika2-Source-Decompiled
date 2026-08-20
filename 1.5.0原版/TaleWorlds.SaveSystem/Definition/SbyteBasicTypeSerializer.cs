using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000049 RID: 73
	internal class SbyteBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002BC RID: 700 RVA: 0x0000D0FF File Offset: 0x0000B2FF
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			writer.WriteSByte((sbyte)value);
		}

		// Token: 0x060002BD RID: 701 RVA: 0x0000D10D File Offset: 0x0000B30D
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return reader.ReadSByte();
		}

		// Token: 0x060002BE RID: 702 RVA: 0x0000D11A File Offset: 0x0000B31A
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 1;
		}
	}
}
