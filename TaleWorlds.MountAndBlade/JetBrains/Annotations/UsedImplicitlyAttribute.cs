using System;

namespace JetBrains.Annotations
{
	// Token: 0x020000E9 RID: 233
	[AttributeUsage(AttributeTargets.All, AllowMultiple = false, Inherited = true)]
	public sealed class UsedImplicitlyAttribute : Attribute
	{
		// Token: 0x0600091C RID: 2332 RVA: 0x0000F7AC File Offset: 0x0000D9AC
		[UsedImplicitly]
		public UsedImplicitlyAttribute() : this(ImplicitUseKindFlags.Default, ImplicitUseTargetFlags.Default)
		{
		}

		// Token: 0x0600091D RID: 2333 RVA: 0x0000F7B6 File Offset: 0x0000D9B6
		[UsedImplicitly]
		public UsedImplicitlyAttribute(ImplicitUseKindFlags useKindFlags, ImplicitUseTargetFlags targetFlags)
		{
			this.UseKindFlags = useKindFlags;
			this.TargetFlags = targetFlags;
		}

		// Token: 0x0600091E RID: 2334 RVA: 0x0000F7CC File Offset: 0x0000D9CC
		[UsedImplicitly]
		public UsedImplicitlyAttribute(ImplicitUseKindFlags useKindFlags) : this(useKindFlags, ImplicitUseTargetFlags.Default)
		{
		}

		// Token: 0x0600091F RID: 2335 RVA: 0x0000F7D6 File Offset: 0x0000D9D6
		[UsedImplicitly]
		public UsedImplicitlyAttribute(ImplicitUseTargetFlags targetFlags) : this(ImplicitUseKindFlags.Default, targetFlags)
		{
		}

		// Token: 0x17000207 RID: 519
		// (get) Token: 0x06000920 RID: 2336 RVA: 0x0000F7E0 File Offset: 0x0000D9E0
		// (set) Token: 0x06000921 RID: 2337 RVA: 0x0000F7E8 File Offset: 0x0000D9E8
		[UsedImplicitly]
		public ImplicitUseKindFlags UseKindFlags { get; private set; }

		// Token: 0x17000208 RID: 520
		// (get) Token: 0x06000922 RID: 2338 RVA: 0x0000F7F1 File Offset: 0x0000D9F1
		// (set) Token: 0x06000923 RID: 2339 RVA: 0x0000F7F9 File Offset: 0x0000D9F9
		[UsedImplicitly]
		public ImplicitUseTargetFlags TargetFlags { get; private set; }
	}
}
