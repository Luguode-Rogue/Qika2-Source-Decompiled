using System;
using System.Reflection;

namespace TaleWorlds.SaveSystem.Definition
{
	// Token: 0x02000059 RID: 89
	public class ContainerDefinition : TypeDefinitionBase
	{
		// Token: 0x17000070 RID: 112
		// (get) Token: 0x060002FC RID: 764 RVA: 0x0000D542 File Offset: 0x0000B742
		// (set) Token: 0x060002FD RID: 765 RVA: 0x0000D54A File Offset: 0x0000B74A
		public Assembly DefinedAssembly { get; private set; }

		// Token: 0x17000071 RID: 113
		// (get) Token: 0x060002FE RID: 766 RVA: 0x0000D553 File Offset: 0x0000B753
		// (set) Token: 0x060002FF RID: 767 RVA: 0x0000D55B File Offset: 0x0000B75B
		public CollectObjectsDelegate CollectObjectsMethod { get; private set; }

		// Token: 0x17000072 RID: 114
		// (get) Token: 0x06000300 RID: 768 RVA: 0x0000D564 File Offset: 0x0000B764
		// (set) Token: 0x06000301 RID: 769 RVA: 0x0000D56C File Offset: 0x0000B76C
		public bool HasNoChildObject { get; private set; }

		// Token: 0x06000302 RID: 770 RVA: 0x0000D575 File Offset: 0x0000B775
		public ContainerDefinition(Type type, ContainerSaveId saveId, Assembly definedAssembly) : base(type, saveId)
		{
			this.DefinedAssembly = definedAssembly;
		}

		// Token: 0x06000303 RID: 771 RVA: 0x0000D586 File Offset: 0x0000B786
		public void InitializeForAutoGeneration(CollectObjectsDelegate collectObjectsDelegate, bool hasNoChildObject)
		{
			this.CollectObjectsMethod = collectObjectsDelegate;
			this.HasNoChildObject = hasNoChildObject;
		}
	}
}
