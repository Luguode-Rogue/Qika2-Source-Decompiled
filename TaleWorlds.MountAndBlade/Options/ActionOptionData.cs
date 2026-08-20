using System;
using TaleWorlds.Engine.Options;

namespace TaleWorlds.MountAndBlade.Options
{
	// Token: 0x02000399 RID: 921
	public class ActionOptionData : IOptionData
	{
		// Token: 0x170009E2 RID: 2530
		// (get) Token: 0x06003501 RID: 13569 RVA: 0x000DB569 File Offset: 0x000D9769
		// (set) Token: 0x06003502 RID: 13570 RVA: 0x000DB571 File Offset: 0x000D9771
		public Action OnAction { get; private set; }

		// Token: 0x06003503 RID: 13571 RVA: 0x000DB57A File Offset: 0x000D977A
		public ActionOptionData(ManagedOptions.ManagedOptionsType managedType, Action onAction)
		{
			this._managedType = managedType;
			this.OnAction = onAction;
		}

		// Token: 0x06003504 RID: 13572 RVA: 0x000DB590 File Offset: 0x000D9790
		public ActionOptionData(NativeOptions.NativeOptionsType nativeType, Action onAction)
		{
			this._nativeType = nativeType;
			this.OnAction = onAction;
		}

		// Token: 0x06003505 RID: 13573 RVA: 0x000DB5A6 File Offset: 0x000D97A6
		public ActionOptionData(string optionTypeId, Action onAction)
		{
			this._actionOptionTypeId = optionTypeId;
			this._nativeType = NativeOptions.NativeOptionsType.None;
			this.OnAction = onAction;
		}

		// Token: 0x06003506 RID: 13574 RVA: 0x000DB5C3 File Offset: 0x000D97C3
		public void Commit()
		{
		}

		// Token: 0x06003507 RID: 13575 RVA: 0x000DB5C5 File Offset: 0x000D97C5
		public float GetDefaultValue()
		{
			return 0f;
		}

		// Token: 0x06003508 RID: 13576 RVA: 0x000DB5CC File Offset: 0x000D97CC
		public object GetOptionType()
		{
			if (this._nativeType != NativeOptions.NativeOptionsType.None)
			{
				return this._nativeType;
			}
			if (this._managedType != ManagedOptions.ManagedOptionsType.Language)
			{
				return this._managedType;
			}
			return this._actionOptionTypeId;
		}

		// Token: 0x06003509 RID: 13577 RVA: 0x000DB5FD File Offset: 0x000D97FD
		public float GetValue(bool forceRefresh)
		{
			return 0f;
		}

		// Token: 0x0600350A RID: 13578 RVA: 0x000DB604 File Offset: 0x000D9804
		public bool IsNative()
		{
			return this._nativeType != NativeOptions.NativeOptionsType.None;
		}

		// Token: 0x0600350B RID: 13579 RVA: 0x000DB612 File Offset: 0x000D9812
		public void SetValue(float value)
		{
		}

		// Token: 0x0600350C RID: 13580 RVA: 0x000DB614 File Offset: 0x000D9814
		public bool IsAction()
		{
			return this._nativeType == NativeOptions.NativeOptionsType.None && this._managedType == ManagedOptions.ManagedOptionsType.Language;
		}

		// Token: 0x0600350D RID: 13581 RVA: 0x000DB62A File Offset: 0x000D982A
		public ValueTuple<string, bool> GetIsDisabledAndReasonID()
		{
			return new ValueTuple<string, bool>(string.Empty, false);
		}

		// Token: 0x04001688 RID: 5768
		private ManagedOptions.ManagedOptionsType _managedType;

		// Token: 0x04001689 RID: 5769
		private NativeOptions.NativeOptionsType _nativeType;

		// Token: 0x0400168A RID: 5770
		private string _actionOptionTypeId;
	}
}
