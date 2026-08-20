using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000045 RID: 69
	internal class UintBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002AC RID: 684 RVA: 0x0000D067 File Offset: 0x0000B267
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			writer.WriteUInt((uint)value);
		}

		// Token: 0x060002AD RID: 685 RVA: 0x0000D075 File Offset: 0x0000B275
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return reader.ReadUInt();
		}

		// Token: 0x060002AE RID: 686 RVA: 0x0000D082 File Offset: 0x0000B282
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 4;
		}
	}
}
