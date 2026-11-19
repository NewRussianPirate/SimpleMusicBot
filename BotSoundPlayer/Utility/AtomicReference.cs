using System.Runtime.CompilerServices;

namespace SoundPlayer.Utility
{
	/// <summary>
	/// Provides atomic read/write operations for managed reference access.
	/// </summary>
	internal struct AtomicReference<T> where T : class?
	{
		private T? _val;

		public T? Value
		{
			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			get => Interlocked.CompareExchange(ref _val, null, null);

			[MethodImpl(MethodImplOptions.AggressiveInlining)]
			set => Interlocked.Exchange(ref _val!, value);
		}

		public T? UnsyncValue
		{
			get => Volatile.Read(ref _val);
			set => Volatile.Write(ref _val, value);
		}

		public AtomicReference(T? val) => _val = val;

		public AtomicReference() { }

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public static explicit operator T?(AtomicReference<T> val) => val.Value;
	}
}
