using System;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000042 RID: 66
	internal class BasicTypeDefinition : TypeDefinitionBase
	{
		// Token: 0x1700006F RID: 111
		// (get) Token: 0x060002A2 RID: 674 RVA: 0x0000D01A File Offset: 0x0000B21A
		// (set) Token: 0x060002A3 RID: 675 RVA: 0x0000D022 File Offset: 0x0000B222
		public IBasicTypeSerializer Serializer { get; private set; }

		// Token: 0x060002A4 RID: 676 RVA: 0x0000D02B File Offset: 0x0000B22B
		public BasicTypeDefinition(Type type, int saveId, IBasicTypeSerializer serializer) : base(type, new TypeSaveId(saveId))
		{
			this.Serializer = serializer;
		}
	}
}
