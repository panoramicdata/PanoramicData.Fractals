namespace PanoramicData.Fractals.Models;

/// <summary>
/// Represents a color palette for fractal rendering
/// </summary>
public partial class ColorPalette
{
	public const string BuiltInCategory = "Built-in";

	public string Name { get; set; } = string.Empty;

	/// <summary>
	/// Group shown in the palette picker
	/// </summary>
	public string Category { get; set; } = BuiltInCategory;

	/// <summary>
	/// Stable identifier used in the URL and the palette picker
	/// </summary>
	public string Id => Category == BuiltInCategory
		? Name.ToLowerInvariant().Replace(" ", "")
		: "mpl-" + Name.ToLowerInvariant();

	public List<ColorStop> Colors { get; set; } = new();

	public static ColorPalette Classic => new()
	{
		Name = "Classic",
		Colors = new()
		{
			new ColorStop(0.0f, 0, 7, 100),
			new ColorStop(0.16f, 32, 107, 203),
			new ColorStop(0.42f, 237, 255, 255),
			new ColorStop(0.6425f, 255, 170, 0),
			new ColorStop(0.8575f, 0, 2, 0),
			new ColorStop(1.0f, 0, 7, 100)
		}
	};

	public static ColorPalette Fire => new()
	{
		Name = "Fire",
		Colors = new()
		{
			new ColorStop(0.0f, 0, 0, 0),
			new ColorStop(0.25f, 128, 0, 0),
			new ColorStop(0.5f, 255, 0, 0),
			new ColorStop(0.75f, 255, 128, 0),
			new ColorStop(1.0f, 255, 255, 0)
		}
	};

	public static ColorPalette Ocean => new()
	{
		Name = "Ocean",
		Colors = new()
		{
			new ColorStop(0.0f, 0, 0, 64),
			new ColorStop(0.33f, 0, 64, 128),
			new ColorStop(0.66f, 0, 128, 192),
			new ColorStop(1.0f, 64, 192, 255)
		}
	};

	public static ColorPalette Grayscale => new()
	{
		Name = "Grayscale",
		Colors = new()
		{
			new ColorStop(0.0f, 0, 0, 0),
			new ColorStop(1.0f, 255, 255, 255)
		}
	};

	public static ColorPalette Rainbow => new()
	{
		Name = "Rainbow",
		Colors = new()
		{
			new ColorStop(0.0f, 255, 0, 0),
			new ColorStop(0.17f, 255, 165, 0),
			new ColorStop(0.33f, 255, 255, 0),
			new ColorStop(0.5f, 0, 255, 0),
			new ColorStop(0.67f, 0, 0, 255),
			new ColorStop(0.83f, 139, 0, 255),
			new ColorStop(1.0f, 255, 0, 0)
		}
	};

	public static ColorPalette Psychedelic => new()
	{
		Name = "Psychedelic",
		Colors = new()
		{
			new ColorStop(0.0f, 255, 0, 255),
			new ColorStop(0.2f, 0, 255, 255),
			new ColorStop(0.4f, 255, 255, 0),
			new ColorStop(0.6f, 255, 0, 0),
			new ColorStop(0.8f, 0, 255, 0),
			new ColorStop(1.0f, 255, 0, 255)
		}
	};

	public static ColorPalette UltraFractal => new()
	{
		Name = "Ultra Fractal",
		Colors = new()
		{
			new ColorStop(0.0f, 66, 30, 15),
			new ColorStop(0.25f, 25, 7, 26),
			new ColorStop(0.5f, 9, 1, 47),
			new ColorStop(0.75f, 4, 4, 73),
			new ColorStop(1.0f, 0, 7, 100)
		}
	};

	public static IReadOnlyList<ColorPalette> BuiltInPalettes { get; } =
	[
		Classic,
		Fire,
		Ocean,
		Grayscale,
		Rainbow,
		Psychedelic,
		UltraFractal
	];

	// Lazy, because static initialization order across partial class files is undefined
	private static readonly Lazy<IReadOnlyList<ColorPalette>> _allPalettes =
		new(() => [.. BuiltInPalettes, .. MatplotlibPalettes]);

	public static IReadOnlyList<ColorPalette> AllPalettes => _allPalettes.Value;

	/// <summary>
	/// Finds a palette by its <see cref="Id"/> or, failing that, by its name (case-insensitive)
	/// </summary>
	public static ColorPalette? Find(string? idOrName)
		=> string.IsNullOrWhiteSpace(idOrName)
			? null
			: AllPalettes.FirstOrDefault(p => p.Id.Equals(idOrName, StringComparison.OrdinalIgnoreCase))
				?? AllPalettes.FirstOrDefault(p => p.Name.Equals(idOrName, StringComparison.OrdinalIgnoreCase));

	/// <summary>
	/// A palette that blends smoothly between evenly spaced colors, given as concatenated RRGGBB hex
	/// </summary>
	private static ColorPalette Smooth(string name, string category, string hex)
	{
		var colors = ParseHex(hex);
		var last = Math.Max(1, colors.Count - 1);
		return new()
		{
			Name = name,
			Category = category,
			Colors = [.. colors.Select((c, i) => new ColorStop(i / (float)last, c.R, c.G, c.B))]
		};
	}

	/// <summary>
	/// A palette of equal-width solid bands, one per color, given as concatenated RRGGBB hex
	/// </summary>
	private static ColorPalette Stepped(string name, string category, string hex)
	{
		var colors = ParseHex(hex);
		var count = (float)colors.Count;
		return new()
		{
			Name = name,
			Category = category,
			Colors = [.. colors.SelectMany((c, i) => new[]
			{
				new ColorStop(i / count, c.R, c.G, c.B),
				new ColorStop((i + 1) / count, c.R, c.G, c.B)
			})]
		};
	}

	private static List<(byte R, byte G, byte B)> ParseHex(string hex)
	{
		var colors = new List<(byte R, byte G, byte B)>(hex.Length / 6);
		for (var i = 0; i + 6 <= hex.Length; i += 6)
		{
			colors.Add((
				Convert.ToByte(hex.Substring(i, 2), 16),
				Convert.ToByte(hex.Substring(i + 2, 2), 16),
				Convert.ToByte(hex.Substring(i + 4, 2), 16)));
		}

		return colors;
	}
}

public record ColorStop(float Position, byte R, byte G, byte B);
