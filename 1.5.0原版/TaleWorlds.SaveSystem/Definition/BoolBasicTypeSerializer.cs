using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000057 RID: 87
	internal class BoolBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002F4 RID: 756 RVA: 0x0000D50C File Offset: 0x0000B70C
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			writer.WriteBool((bool)value);
		}

		// Token: 0x060002F5 RID: 757 RVA: 0x0000D51A File Offset: 0x0000B71A
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return reader.ReadBool();
		}

		// Token: 0x060002F6 RID: 758 RVA: 0x0000D527 File Offset: 0x0000B727
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 1;
		}
	}
}
