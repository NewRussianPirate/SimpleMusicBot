using System.Runtime.CompilerServices;

namespace SoundPlayer.Utility
{
	/// <summary>
	/// Atomic bool with uint32, e.g. Interlocked.Exchange() with bool overload that doesn't exists until net9.0
	/// </summary>
	internal struct AtomicFlag
	{
#if NETSTANDARD2_1
        private volatile int _flag;
#else
		private volatile uint _flag;
#endif

		public bool Value
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get
			{
				unsafe
				{
					var b = Interlocked.CompareExchange(ref _flag, 1, 1);
					return *(bool*)&b;
				}
			}

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set
			{
				unsafe
				{
					Interlocked.Exchange(ref _flag, *(byte*)&value);
				}
			}
		}

		public bool UnsyncValue
		{
			get
			{
				unsafe
				{
					return *(bool*)Unsafe.AsRef(ref _flag);
				}
			}
			set
			{
				unsafe
				{
					_flag = *(byte*)&value;
				}
			}
		}

#if NETSTANDARD2_1
        public AtomicFlag(bool value) => _flag = Convert.ToInt32(value);
#else
		public AtomicFlag(bool value) => _flag = Convert.ToUInt32(value);
#endif

		public AtomicFlag() => _flag = 0;

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static explicit operator bool(AtomicFlag val) => val.Value;
	}
}
