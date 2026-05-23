using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json;

namespace QuickSheetColor;

class Program
{
    // CSS named colors (subset of most common ones)
    static readonly Dictionary<string, (byte R, byte G, byte B)> NamedColors = new(StringComparer.OrdinalIgnoreCase)
    {
        {"black",(0,0,0)},{"white",(255,255,255)},{"red",(255,0,0)},{"lime",(0,255,0)},
        {"blue",(0,0,255)},{"yellow",(255,255,0)},{"cyan",(0,255,255)},{"magenta",(255,0,255)},
        {"silver",(192,192,192)},{"gray",(128,128,128)},{"grey",(128,128,128)},
        {"maroon",(128,0,0)},{"olive",(128,128,0)},{"green",(0,128,0)},
        {"purple",(128,0,128)},{"teal",(0,128,128)},{"navy",(0,0,128)},
        {"orange",(255,165,0)},{"orangered",(255,69,0)},{"tomato",(255,99,71)},
        {"coral",(255,127,80)},{"salmon",(250,128,114)},{"hotpink",(255,105,180)},
        {"pink",(255,192,203)},{"deeppink",(255,20,147)},{"violet",(238,130,238)},
        {"fuchsia",(255,0,255)},{"orchid",(218,112,214)},{"plum",(221,160,221)},
        {"lavender",(230,230,250)},{"indigo",(75,0,130)},{"slateblue",(106,90,205)},
        {"mediumpurple",(147,112,219)},{"royalblue",(65,105,225)},{"steelblue",(70,130,180)},
        {"dodgerblue",(30,144,255)},{"deepskyblue",(0,191,255)},{"skyblue",(135,206,235)},
        {"lightblue",(173,216,230)},{"lightcyan",(224,255,255)},{"turquoise",(64,224,208)},
        {"mediumturquoise",(72,209,204)},{"aquamarine",(127,255,212)},{"aqua",(0,255,255)},
        {"springgreen",(0,255,127)},{"limegreen",(50,205,50)},{"seagreen",(46,139,87)},
        {"forestgreen",(34,139,34)},{"darkgreen",(0,100,0)},{"yellowgreen",(154,205,50)},
        {"chartreuse",(127,255,0)},{"greenyellow",(173,255,47)},{"gold",(255,215,0)},
        {"goldenrod",(218,165,32)},{"darkgoldenrod",(184,134,11)},{"khaki",(240,230,140)},
        {"peachpuff",(255,218,185)},{"moccasin",(255,228,181)},{"bisque",(255,228,196)},
        {"wheat",(245,222,179)},{"burlywood",(222,184,135)},{"tan",(210,180,140)},
        {"sandybrown",(244,164,96)},{"peru",(205,133,63)},{"chocolate",(210,105,30)},
        {"saddlebrown",(139,69,19)},{"sienna",(160,82,45)},{"brown",(165,42,42)},
        {"firebrick",(178,34,34)},{"darkred",(139,0,0)},{"crimson",(220,20,60)},
        {"snow",(255,250,250)},{"floralwhite",(255,250,240)},{"ivory",(255,255,240)},
        {"linen",(250,240,230)},{"antiquewhite",(250,235,215)},{"oldlace",(253,245,230)},
        {"beige",(245,245,220)},{"cornsilk",(255,248,220)},{"lightyellow",(255,255,224)},
        {"lightgoldenrodyellow",(250,250,210)},{"honeydew",(240,255,240)},
        {"mintcream",(245,255,250)},{"azure",(240,255,255)},{"aliceblue",(240,248,255)},
        {"ghostwhite",(248,248,255)},{"whitesmoke",(245,245,245)},{"seashell",(255,245,238)},
        {"mistyrose",(255,228,225)},{"blanchedalmond",(255,235,205)},
        {"papayawhip",(255,239,213)},{"lemonchiffon",(255,250,205)},
        {"lightgreen",(144,238,144)},{"palegreen",(152,251,152)},
        {"darkseagreen",(143,188,143)},{"mediumseagreen",(60,179,113)},
        {"lightseagreen",(32,178,170)},{"darkcyan",(0,139,139)},{"cadetblue",(95,158,160)},
        {"powderblue",(176,224,230)},{"lightsteelblue",(176,196,222)},
        {"cornflowerblue",(100,149,237)},{"mediumblue",(0,0,205)},{"darkblue",(0,0,139)},
        {"midnightblue",(25,25,112)},{"blueviolet",(138,43,226)},{"darkviolet",(148,0,211)},
        {"darkorchid",(153,50,204)},{"darkmagenta",(139,0,139)},{"mediumvioletred",(199,21,133)},
        {"palevioletred",(219,112,147)},{"rosybrown",(188,143,143)},{"lightcoral",(240,128,128)},
        {"indianred",(205,92,92)},{"darksalmon",(233,150,122)},{"lightsalmon",(255,160,122)},
        {"navajowhite",(255,222,173)},{"darkkhaki",(189,183,107)},
        {"palegoldenrod",(238,232,170)},{"yellow2",(255,255,0)},
        {"slategray",(112,128,144)},{"slategrey",(112,128,144)},
        {"lightslategray",(119,136,153)},{"lightslategrey",(119,136,153)},
        {"darkgray",(169,169,169)},{"darkgrey",(169,169,169)},{"dimgray",(105,105,105)},
        {"dimgrey",(105,105,105)},{"gainsboro",(220,220,220)},
        {"mediumspringgreen",(0,250,154)},{"darkturquoise",(0,206,209)},
        {"mediumaquamarine",(102,205,170)},{"darkolivegreen",(85,107,47)},
        {"olivedrab",(107,142,35)},{"darkslategray",(47,79,79)},{"darkslategrey",(47,79,79)},
        {"mediumslateblue",(123,104,238)},{"darkorchid2",(153,50,204)},
        {"lightyellow2",(255,255,224)},{"mediumorchid",(186,85,211)},
        {"thistle",(216,191,216)},{"rebeccapurple",(102,51,153)},
    };

    static void Main(string[] args)
    {
        string line;
        string? activationId = null;

        while ((line = Console.ReadLine()!) != null)
        {
            JsonDocument doc;
            try { doc = JsonDocument.Parse(line); }
            catch { continue; }

            var root = doc.RootElement;
            if (!root.TryGetProperty("type", out var typeProp)) continue;
            string type = typeProp.GetString() ?? "";

            if (type == "init")
            {
                Console.WriteLine("""{"type":"register","name":"quicksheet-color","prefix":"color","version":"1.0.0"}""");
            }
            else if (type == "activate")
            {
                activationId = root.TryGetProperty("id", out var idProp) ? idProp.GetString() : null;

                string param = "";
                if (root.TryGetProperty("params", out var paramsEl) && paramsEl.ValueKind == JsonValueKind.Array)
                {
                    var enumerator = paramsEl.EnumerateArray();
                    if (enumerator.MoveNext()) param = enumerator.Current.GetString() ?? "";
                }
                else if (root.TryGetProperty("value", out var valEl))
                {
                    param = valEl.GetString() ?? "";
                    if (param.StartsWith("color:", StringComparison.OrdinalIgnoreCase))
                        param = param[6..].Trim();
                }

                var cells = BuildColorCells(param.Trim());
                var payload = new
                {
                    type = "write",
                    id = activationId,
                    cells
                };
                Console.WriteLine(JsonSerializer.Serialize(payload));
            }
        }
    }

    static List<object> BuildColorCells(string input)
    {
        var cells = new List<object>();

        if (string.IsNullOrWhiteSpace(input))
        {
            cells.Add(Cell(0, 0, "color: <hex|rgb()|hsl()|name|palette <hex>>"));
            return cells;
        }

        bool palette = false;
        string colorInput = input;
        if (input.StartsWith("palette ", StringComparison.OrdinalIgnoreCase))
        {
            palette = true;
            colorInput = input[8..].Trim();
        }

        (byte r, byte g, byte b, string? err) = ParseColor(colorInput);
        if (err != null)
        {
            cells.Add(Cell(0, 0, $"⚠ {err}"));
            return cells;
        }

        if (palette)
        {
            return BuildPaletteCells(r, g, b, colorInput);
        }

        // Determine the closest CSS name
        string cssName = FindClosestName(r, g, b);

        // Swatch: ANSI background block
        string swatch = AnsiSwatch(r, g, b);

        cells.Add(Cell(0, 0, $"{swatch} #{r:X2}{g:X2}{b:X2}"));
        cells.Add(Cell(0, 1, $"  RGB   rgb({r}, {g}, {b})"));

        (double h, double s, double l) = RgbToHsl(r, g, b);
        cells.Add(Cell(0, 2, $"  HSL   hsl({h:F0}, {s:F1}%, {l:F1}%)"));

        (double cy, double cm, double ck, double kk) = RgbToCmyk(r, g, b);
        cells.Add(Cell(0, 3, $"  CMYK  cmyk({cy:F0}%, {cm:F0}%, {ck:F0}%, {kk:F0}%)"));

        cells.Add(Cell(0, 4, $"  Name  {cssName}"));

        double lum = RelativeLuminance(r, g, b);
        string wcagOnWhite = ContrastRatio(lum, 1.0);
        string wcagOnBlack = ContrastRatio(lum, 0.0);
        cells.Add(Cell(0, 5, $"  Lum   {lum:F3}  WCAG vs ⬜ {wcagOnWhite}  vs ⬛ {wcagOnBlack}"));

        return cells;
    }

    static List<object> BuildPaletteCells(byte r, byte g, byte b, string baseLabel)
    {
        var cells = new List<object>();
        (double h, double s, double l) = RgbToHsl(r, g, b);

        cells.Add(Cell(0, 0, $"🎨 Palette for {baseLabel}"));
        cells.Add(Cell(0, 1, $"  Base         {SwatchHex(r, g, b)}"));

        // Complementary (180°)
        var (cr, cg, cb) = HslToRgb((h + 180) % 360, s, l);
        cells.Add(Cell(0, 2, $"  Complementary {SwatchHex(cr, cg, cb)}"));

        // Analogous (±30°)
        var (a1r, a1g, a1b) = HslToRgb((h + 30) % 360, s, l);
        var (a2r, a2g, a2b) = HslToRgb((h + 330) % 360, s, l);
        cells.Add(Cell(0, 3, $"  Analogous+    {SwatchHex(a1r, a1g, a1b)}"));
        cells.Add(Cell(0, 4, $"  Analogous-    {SwatchHex(a2r, a2g, a2b)}"));

        // Triadic (±120°)
        var (t1r, t1g, t1b) = HslToRgb((h + 120) % 360, s, l);
        var (t2r, t2g, t2b) = HslToRgb((h + 240) % 360, s, l);
        cells.Add(Cell(0, 5, $"  Triadic+      {SwatchHex(t1r, t1g, t1b)}"));
        cells.Add(Cell(0, 6, $"  Triadic-      {SwatchHex(t2r, t2g, t2b)}"));

        // Tints (lighten)
        var (tn1r, tn1g, tn1b) = HslToRgb(h, s, Math.Min(l + 15, 95));
        var (tn2r, tn2g, tn2b) = HslToRgb(h, s, Math.Min(l + 30, 95));
        cells.Add(Cell(0, 7, $"  Tint +15%     {SwatchHex(tn1r, tn1g, tn1b)}"));
        cells.Add(Cell(0, 8, $"  Tint +30%     {SwatchHex(tn2r, tn2g, tn2b)}"));

        // Shades (darken)
        var (sh1r, sh1g, sh1b) = HslToRgb(h, s, Math.Max(l - 15, 5));
        var (sh2r, sh2g, sh2b) = HslToRgb(h, s, Math.Max(l - 30, 5));
        cells.Add(Cell(0, 9, $"  Shade -15%    {SwatchHex(sh1r, sh1g, sh1b)}"));
        cells.Add(Cell(0, 10, $"  Shade -30%    {SwatchHex(sh2r, sh2g, sh2b)}"));

        return cells;
    }

    static string SwatchHex(byte r, byte g, byte b) =>
        $"{AnsiSwatch(r, g, b)} #{r:X2}{g:X2}{b:X2}";

    static string AnsiSwatch(byte r, byte g, byte b) =>
        $"\x1b[48;2;{r};{g};{b}m   \x1b[0m";

    static object Cell(int r, int c, string v) => new { r, c, v };

    // ────────────────────────────────── Parsing ──────────────────────────────

    static (byte r, byte g, byte b, string? err) ParseColor(string input)
    {
        input = input.Trim();

        // #rrggbb or #rgb
        if (input.StartsWith('#'))
        {
            string hex = input[1..];
            if (hex.Length == 3)
                hex = $"{hex[0]}{hex[0]}{hex[1]}{hex[1]}{hex[2]}{hex[2]}";
            if (hex.Length == 6 &&
                byte.TryParse(hex[0..2], NumberStyles.HexNumber, null, out byte r) &&
                byte.TryParse(hex[2..4], NumberStyles.HexNumber, null, out byte g) &&
                byte.TryParse(hex[4..6], NumberStyles.HexNumber, null, out byte b))
                return (r, g, b, null);
            return (0, 0, 0, $"Invalid hex: {input}");
        }

        // rgb(r, g, b)
        if (input.StartsWith("rgb(", StringComparison.OrdinalIgnoreCase) && input.EndsWith(')'))
        {
            var parts = input[4..^1].Split(',');
            if (parts.Length == 3 &&
                byte.TryParse(parts[0].Trim(), out byte r) &&
                byte.TryParse(parts[1].Trim(), out byte g) &&
                byte.TryParse(parts[2].Trim(), out byte b))
                return (r, g, b, null);
            return (0, 0, 0, $"Invalid rgb(): {input}");
        }

        // hsl(h, s%, l%)
        if (input.StartsWith("hsl(", StringComparison.OrdinalIgnoreCase) && input.EndsWith(')'))
        {
            var parts = input[4..^1].Split(',');
            if (parts.Length == 3 &&
                double.TryParse(parts[0].Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out double h) &&
                double.TryParse(parts[1].Trim().TrimEnd('%'), NumberStyles.Float, CultureInfo.InvariantCulture, out double s) &&
                double.TryParse(parts[2].Trim().TrimEnd('%'), NumberStyles.Float, CultureInfo.InvariantCulture, out double l))
            {
                var (r, g, b) = HslToRgb(h, s, l);
                return (r, g, b, null);
            }
            return (0, 0, 0, $"Invalid hsl(): {input}");
        }

        // CSS named color
        if (NamedColors.TryGetValue(input, out var rgb))
            return (rgb.R, rgb.G, rgb.B, null);

        return (0, 0, 0, $"Unknown color: '{input}'");
    }

    // ─────────────────────────── Color Math ─────────────────────────────────

    static (double h, double s, double l) RgbToHsl(byte r, byte g, byte b)
    {
        double rf = r / 255.0, gf = g / 255.0, bf = b / 255.0;
        double max = Math.Max(rf, Math.Max(gf, bf));
        double min = Math.Min(rf, Math.Min(gf, bf));
        double l = (max + min) / 2.0;
        if (max == min) return (0, 0, l * 100);

        double d = max - min;
        double s = l > 0.5 ? d / (2 - max - min) : d / (max + min);
        double h = max == rf ? (gf - bf) / d + (gf < bf ? 6 : 0)
                 : max == gf ? (bf - rf) / d + 2
                 : (rf - gf) / d + 4;
        return (h * 60, s * 100, l * 100);
    }

    static (byte r, byte g, byte b) HslToRgb(double h, double s, double l)
    {
        s /= 100; l /= 100;
        if (s == 0) { byte v = (byte)(l * 255); return (v, v, v); }
        double q = l < 0.5 ? l * (1 + s) : l + s - l * s;
        double p = 2 * l - q;
        double r = HueToRgb(p, q, h / 360 + 1.0 / 3);
        double g = HueToRgb(p, q, h / 360);
        double bv = HueToRgb(p, q, h / 360 - 1.0 / 3);
        return ((byte)(r * 255), (byte)(g * 255), (byte)(bv * 255));
    }

    static double HueToRgb(double p, double q, double t)
    {
        if (t < 0) t += 1; if (t > 1) t -= 1;
        if (t < 1.0 / 6) return p + (q - p) * 6 * t;
        if (t < 1.0 / 2) return q;
        if (t < 2.0 / 3) return p + (q - p) * (2.0 / 3 - t) * 6;
        return p;
    }

    static (double c, double m, double y, double k) RgbToCmyk(byte r, byte g, byte b)
    {
        double rf = r / 255.0, gf = g / 255.0, bf = b / 255.0;
        double k = 1 - Math.Max(rf, Math.Max(gf, bf));
        if (k == 1) return (0, 0, 0, 100);
        double c = (1 - rf - k) / (1 - k) * 100;
        double m = (1 - gf - k) / (1 - k) * 100;
        double y = (1 - bf - k) / (1 - k) * 100;
        return (c, m, y, k * 100);
    }

    static double RelativeLuminance(byte r, byte g, byte b)
    {
        static double Lin(double c) => c <= 0.03928 ? c / 12.92 : Math.Pow((c + 0.055) / 1.055, 2.4);
        return 0.2126 * Lin(r / 255.0) + 0.7152 * Lin(g / 255.0) + 0.0722 * Lin(b / 255.0);
    }

    static string ContrastRatio(double lum1, double lum2)
    {
        double lighter = Math.Max(lum1, lum2);
        double darker = Math.Min(lum1, lum2);
        double ratio = (lighter + 0.05) / (darker + 0.05);
        string grade = ratio >= 7 ? "AAA" : ratio >= 4.5 ? "AA" : ratio >= 3 ? "AA-lg" : "FAIL";
        return $"{ratio:F1}:1 ({grade})";
    }

    static string FindClosestName(byte r, byte g, byte b)
    {
        string best = "unknown";
        int bestDist = int.MaxValue;
        foreach (var (name, c) in NamedColors)
        {
            int dr = r - c.R, dg = g - c.G, db = b - c.B;
            int dist = dr * dr + dg * dg + db * db;
            if (dist < bestDist) { bestDist = dist; best = name; }
            if (dist == 0) break;
        }
        return best;
    }
}
