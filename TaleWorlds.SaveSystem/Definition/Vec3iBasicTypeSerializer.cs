using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000051 RID: 81
	internal class Vec3iBasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002DC RID: 732 RVA: 0x0000D288 File Offset: 0x0000B488
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			Vec3i vec = (Vec3i)value;
			writer.WriteVec3Int(vec);
		}

		// Token: 0x060002DD RID: 733 RVA: 0x0000D2A3 File Offset: 0x0000B4A3
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			return reader.ReadVec3Int();
		}

		// Token: 0x060002DE RID: 734 RVA: 0x0000D2B0 File Offset: 0x0000B4B0
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 12;
		}
	}
}
