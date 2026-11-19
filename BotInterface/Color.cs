using System.Runtime.CompilerServices;

namespace BotInterface
{
#pragma warning disable CS1591
	// Just keep a few "predefined" colors separately from main struct implementation.
	public readonly partial record struct Color
	{
		public static readonly Color Green = new(0x2ECC71);

		public static readonly Color Orange = new(0xE67E22);

		public static readonly Color Red = new(0xE74C3C);

		public static readonly Color Blue = new(0x3498DB);

		public static readonly Color DiscordMainBlue = new(0x5865F2);

		public static readonly Color DiscordDarkGrey = new(0x99AAB5);

		public static readonly Color DarkSpringGreen = new(0x22714D);

		public static readonly Color LavanderPurple = new(0x948CC4);
	}

	/// <summary>
	/// Represents color as <see cref="uint"/>
	/// </summary>
	public readonly partial record struct Color
	{
		private const uint MAX_DEC_VALUE = 0xFFFFFF;

		public readonly uint Value;

		public readonly byte R => unchecked((byte)(Value >> 16));
		public readonly byte G => unchecked((byte)(Value >> 8));
		public readonly byte B => unchecked((byte)(Value));

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Color(uint value)
		{
			if (value > MAX_DEC_VALUE)
				throw new ArgumentOutOfRangeException($"{nameof(value)} can't be > than {MAX_DEC_VALUE}");
			Value = value;
		}

		[MethodImpl(MethodImplOptions.AggressiveInlining)]
		public Color(byte r, byte g, byte b)
		{
			uint value = ((uint)r << 16) | ((uint)g << 8) | (uint)b;
			if (value > MAX_DEC_VALUE)
				throw new ArgumentOutOfRangeException($"Color value can't be > than {MAX_DEC_VALUE}.");
			Value = value;
		}

		public static implicit operator Color(uint value) => new Color(value);

		public static implicit operator Color?(uint? value) => value.HasValue ? new Color(value!.Value) : null;

		public static implicit operator Color((byte r, byte g, byte b) colorBytes) => new Color(colorBytes.r, colorBytes.g, colorBytes.b);

		public static implicit operator uint(Color color) => color.Value;

		public static implicit operator uint?(Color? color) => color.HasValue ? color.Value : null;
	}
#pragma warning restore CS1591
}
