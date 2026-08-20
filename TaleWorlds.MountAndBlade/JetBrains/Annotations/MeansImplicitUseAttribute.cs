using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000EA RID: 234
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false, Inherited = true)]
	public sealed class MeansImplicitUseAttribute : Attribute
	{
		// Token: 0x06000924 RID: 2340 RVA: 0x0000F802 File Offset: 0x0000DA02
		[UsedImplicitly]
		public MeansImplicitUseAttribute() : this(ImplicitUseKindFlags.Default, ImplicitUseTargetFlags.Default)
		{
		}

		// Token: 0x06000925 RID: 2341 RVA: 0x0000F80C File Offset: 0x0000DA0C
		[UsedImplicitly]
		public MeansImplicitUseAttribute(ImplicitUseKindFlags useKindFlags, ImplicitUseTargetFlags targetFlags)
		{
			this.UseKindFlags = useKindFlags;
			this.TargetFlags = targetFlags;
		}

		// Token: 0x06000926 RID: 2342 RVA: 0x0000F822 File Offset: 0x0000DA22
		[UsedImplicitly]
		public MeansImplicitUseAttribute(ImplicitUseKindFlags useKindFlags) : this(useKindFlags, ImplicitUseTargetFlags.Default)
		{
		}

		// Token: 0x06000927 RID: 2343 RVA: 0x0000F82C File Offset: 0x0000DA2C
		[UsedImplicitly]
		public MeansImplicitUseAttribute(ImplicitUseTargetFlags targetFlags) : this(ImplicitUseKindFlags.Default, targetFlags)
		{
		}

		// Token: 0x17000209 RID: 521
		// (get) Token: 0x06000928 RID: 2344 RVA: 0x0000F836 File Offset: 0x0000DA36
		// (set) Token: 0x06000929 RID: 2345 RVA: 0x0000F83E File Offset: 0x0000DA3E
		[UsedImplicitly]
		public ImplicitUseKindFlags UseKindFlags { get; private set; }

		// Token: 0x1700020A RID: 522
		// (get) Token: 0x0600092A RID: 2346 RVA: 0x0000F847 File Offset: 0x0000DA47
		// (set) Token: 0x0600092B RID: 2347 RVA: 0x0000F84F File Offset: 0x0000DA4F
		[UsedImplicitly]
		public ImplicitUseTargetFlags TargetFlags { get; private set; }
	}
}
