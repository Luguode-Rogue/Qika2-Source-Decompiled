using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000046 RID: 70
	internal class ShortBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002B0 RID: 688 RVA: 0x0000D08D File Offset: 0x0000B28D
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			writer.WriteShort((short)value);
		}

		// Token: 0x060002B1 RID: 689 RVA: 0x0000D09B File Offset: 0x0000B29B
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return reader.ReadShort();
		}

		// Token: 0x060002B2 RID: 690 RVA: 0x0000D0A8 File Offset: 0x0000B2A8
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 2;
		}
	}
}
