using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000048 RID: 72
	internal class ByteBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002B8 RID: 696 RVA: 0x0000D0D9 File Offset: 0x0000B2D9
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			writer.WriteByte((byte)value);
		}

		// Token: 0x060002B9 RID: 697 RVA: 0x0000D0E7 File Offset: 0x0000B2E7
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return reader.ReadByte();
		}

		// Token: 0x060002BA RID: 698 RVA: 0x0000D0F4 File Offset: 0x0000B2F4
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 1;
		}
	}
}
