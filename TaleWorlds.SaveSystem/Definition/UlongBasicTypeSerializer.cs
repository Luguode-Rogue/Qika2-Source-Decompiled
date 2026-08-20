using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x0200004D RID: 77
	internal class UlongBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002CC RID: 716 RVA: 0x0000D197 File Offset: 0x0000B397
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			writer.WriteULong((ulong)value);
		}

		// Token: 0x060002CD RID: 717 RVA: 0x0000D1A5 File Offset: 0x0000B3A5
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return reader.ReadULong();
		}

		// Token: 0x060002CE RID: 718 RVA: 0x0000D1B2 File Offset: 0x0000B3B2
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 8;
		}
	}
}
