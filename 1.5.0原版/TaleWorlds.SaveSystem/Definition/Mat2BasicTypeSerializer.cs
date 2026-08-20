using System;
using TaleWorlds.Library;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000052 RID: 82
	internal class Mat2BasicTypeSerializer : IBasicTypeSerializer
	{
		// Token: 0x060002E0 RID: 736 RVA: 0x0000D2BC File Offset: 0x0000B4BC
		void IBasicTypeSerializer.Serialize(IWriter writer, object value)
		{
			Mat2 mat = (Mat2)value;
			writer.WriteVec2(mat.s);
			writer.WriteVec2(mat.f);
		}

		// Token: 0x060002E1 RID: 737 RVA: 0x0000D2E8 File Offset: 0x0000B4E8
		object IBasicTypeSerializer.Deserialize(IReader reader)
		{
			Vec2 vec = reader.ReadVec2();
			Vec2 vec2 = reader.ReadVec2();
			return new Mat2(vec.x, vec.y, vec2.x, vec2.y);
		}

		// Token: 0x060002E2 RID: 738 RVA: 0x0000D325 File Offset: 0x0000B525
		int IBasicTypeSerializer.GetSizeInBytes()
		{
			return 16;
		}
	}
}
