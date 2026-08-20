using System;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x0200006E RID: 110
	public class TypeDefinitionBase
	{
		// Token: 0x17000095 RID: 149
		// (get) Token: 0x060003BF RID: 959 RVA: 0x0001148C File Offset: 0x0000F68C
		// (set) Token: 0x060003C0 RID: 960 RVA: 0x00011494 File Offset: 0x0000F694
		public SaveId SaveId { get; private set; }

		// Token: 0x17000096 RID: 150
		// (get) Token: 0x060003C1 RID: 961 RVA: 0x0001149D File Offset: 0x0000F69D
		// (set) Token: 0x060003C2 RID: 962 RVA: 0x000114A5 File Offset: 0x0000F6A5
		public Type Type { get; private set; }

		// Token: 0x17000097 RID: 151
		// (get) Token: 0x060003C3 RID: 963 RVA: 0x000114AE File Offset: 0x0000F6AE
		// (set) Token: 0x060003C4 RID: 964 RVA: 0x000114B6 File Offset: 0x0000F6B6
		public byte TypeLevel { get; private set; }

		// Token: 0x060003C5 RID: 965 RVA: 0x000114BF File Offset: 0x0000F6BF
		protected TypeDefinitionBase(Type type, SaveId saveId)
		{
			this.Type = type;
			this.SaveId = saveId;
			this.TypeLevel = TypeDefinitionBase.GetClassLevel(type);
		}

		// Token: 0x060003C6 RID: 966 RVA: 0x000114E4 File Offset: 0x0000F6E4
		public static byte GetClassLevel(Type type)
		{
			byte b = 1;
			if (type.IsClass)
			{
				Type type2 = type;
				while (type2 != typeof(object))
				{
					b += 1;
					type2 = type2.BaseType;
				}
			}
			return b;
		}
	}
}
