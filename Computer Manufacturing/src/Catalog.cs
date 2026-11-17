// Computer Manufacturing - the four hardware add-ons, their components and prices.
// Numbers come from docs/reference/computer-manufacturing-design.md.
using System.Collections.Generic;
using System.Text;

namespace ComputerManufacturing
{
    public class Part
    {
        public string Name;
        public string Icon;        // one of the game's built-in manufacturing icons
        public float Price;        // per single unit; the game charges 1,000 x this per box
        public int Time;
        public string Feature;     // add-on feature this part depends on, or null when always included
        public string Group;       // "Motherboard", "Case" or "Final": the assembly step it goes into

        public Part(string name, string icon, float price, int time, string group, string feature = null)
        {
            Name = name; Icon = icon; Price = price; Time = time; Group = group; Feature = feature;
        }
    }

    public class ExtraFeature
    {
        public string Name;        // add-on feature, also the name of the part it requires
        public string OsFeature;   // feature of the parent operating system that requires it
        public ExtraFeature(string name, string osFeature) { Name = name; OsFeature = osFeature; }
    }

    public class AddOnDef
    {
        public string Name;
        public string Description;
        public float SellingPrice;
        public string[] Furniture;     // vanilla furniture this product stands for (used by later build steps)
        public Part[] Parts;
        public ExtraFeature[] Extras = new ExtraFeature[0];
    }

    public static class Catalog
    {
        public const string OsType = "Operating System";
        public const string OsCategory = "Computer";

        public const string Computer = "Computer";
        public const string Tower = "Tower server";
        public const string Rack = "Server rack";
        public const string BigRack = "Big server rack";

        public static readonly AddOnDef[] All =
        {
            new AddOnDef
            {
                Name = Computer,
                Description = "A desktop computer sold with this operating system.",
                SellingPrice = 1200f,
                Furniture = new[] { "OldComputer", "90sComputer", "Laptop", "ModernComputer", "RGBComputer", "HoloComputer" },
                Parts = new[]
                {
                    // Minimum build: $600 per unit.
                    new Part("Processor", "Microchip", 132f, 16, "Motherboard"),
                    new Part("Memory", "Microchip", 60f, 8, "Motherboard"),
                    new Part("Sound card", "Speaker", 30f, 4, "Motherboard"),
                    new Part("Motherboard", "PCB", 72f, 8, "Final"),
                    new Part("Power supply", "Battery", 36f, 4, "Case"),
                    new Part("Hard drive", "Harddrive", 72f, 8, "Case"),
                    new Part("Disk drive", "Harddrive", 36f, 4, "Case"),
                    new Part("Case", "PlasticCase", 30f, 8, "Final"),
                    new Part("Monitor", "LCD", 108f, 8, "Final"),
                    new Part("Keyboard and mouse", "Joystick", 24f, 4, "Final"),
                    // Required by features of the operating system.
                    new Part("Graphics card", "Microchip", 72f, 8, "Motherboard", "Graphics card"),
                    new Part("Network card", "USB", 24f, 4, "Motherboard", "Network card"),
                    new Part("Wireless card", "Antenna", 24f, 4, "Motherboard", "Wireless card"),
                    new Part("Speakers", "Speaker", 18f, 4, "Final", "Speakers"),
                    new Part("Microphone", "Speaker", 12f, 4, "Final", "Microphone"),
                    new Part("RGB lighting", "LED", 12f, 4, "Case", "RGB lighting"),
                },
                Extras = new[]
                {
                    new ExtraFeature("Graphics card", "3D rendering"),
                    new ExtraFeature("Network card", "Network"),
                    new ExtraFeature("Wireless card", "Wireless"),
                    new ExtraFeature("Speakers", "Surround sound"),
                    new ExtraFeature("Microphone", "Speech recognition"),
                    new ExtraFeature("RGB lighting", "RGB Lighting"),
                }
            },
            Server(Tower, "A tower server sold with this operating system.", 3200f, "Tower", 1f),
            Server(Rack, "A server rack sold with this operating system.", 6400f, "Rack", 2f),
            Server(BigRack, "A big server rack sold with this operating system.", 20000f, "Big Rack", 6.25f),
        };

        // Tower costs $1,600 per unit; the rack is 2x and the big rack 6.25x the same parts.
        private static AddOnDef Server(string name, string description, float price, string furniture, float scale)
        {
            return new AddOnDef
            {
                Name = name,
                Description = description,
                SellingPrice = price,
                Furniture = new[] { furniture },
                Parts = new[]
                {
                    new Part("Processor", "Microchip", 400f * scale, 16, "Motherboard"),
                    new Part("Memory", "Microchip", 240f * scale, 8, "Motherboard"),
                    new Part("Network card", "USB", 128f * scale, 4, "Motherboard"),
                    new Part("Motherboard", "PCB", 240f * scale, 8, "Final"),
                    new Part("Power supply", "Battery", 128f * scale, 4, "Case"),
                    new Part("Hard drive", "Harddrive", 240f * scale, 8, "Case"),
                    new Part("Cooling", "Thermostat", 96f * scale, 4, "Case"),
                    new Part("Case", "PlasticCase", 128f * scale, 8, "Final"),
                }
            };
        }

        public static bool IsOurs(SoftwareAddOn addon)
        {
            if (addon == null || addon.Name == null) return false;
            foreach (AddOnDef d in All)
                if (d.Name == addon.Name) return true;
            return false;
        }

        /// <summary>
        /// Writes the add-on in the game's own TyD format, so the game's loader builds it.
        /// Extras whose operating system feature does not exist in this game are left out, with their part.
        /// </summary>
        public static string ToTyd(AddOnDef def, SoftwareType os, string spec, string design, List<string> skipped)
        {
            var extras = new List<ExtraFeature>();
            foreach (ExtraFeature e in def.Extras)
            {
                if (os.Features != null && os.Features.ContainsKey(e.OsFeature)) extras.Add(e);
                else skipped.Add(def.Name + ": " + e.Name + " (no OS feature named " + e.OsFeature + ")");
            }
            var parts = new List<Part>();
            foreach (Part p in def.Parts)
            {
                if (p.Feature == null) { parts.Add(p); continue; }
                foreach (ExtraFeature e in extras)
                    if (e.Name == p.Feature) { parts.Add(p); break; }
            }

            var sb = new StringBuilder();
            sb.Append("AddOn\n{\n");
            Line(sb, 1, "Name", def.Name);
            Line(sb, 1, "Description", def.Description);
            Line(sb, 1, "NameGenerator", "Console");   // required by the game loader; the player can type any name
            Line(sb, 1, "IdealPrice", Num(def.SellingPrice));
            Line(sb, 1, "OptimalDevTime", "3");
            Line(sb, 1, "Retention", "60");
            Line(sb, 1, "Categories", OsCategory);
            Line(sb, 1, "PerUser", "1");
            sb.Append("\tManufacturing\n\t{\n\t\tComponents\n\t\t[\n");
            foreach (Part p in parts)
            {
                sb.Append("\t\t\t{\n");
                Line(sb, 4, "Name", p.Name);
                Line(sb, 4, "BuiltInThumbnail", p.Icon);
                Line(sb, 4, "Price", Num(p.Price));
                Line(sb, 4, "Time", p.Time.ToString());
                if (p.Feature != null) Line(sb, 4, "DependsOn", p.Feature);
                sb.Append("\t\t\t}\n");
            }
            sb.Append("\t\t]\n\t\tProcesses\n\t\t[\n");
            Process(sb, parts, "Motherboard");
            Process(sb, parts, "Case");
            Process(sb, parts, "Final");
            sb.Append("\t\t]\n");
            Line(sb, 2, "FinalTime", "8");
            if (design != null) Line(sb, 2, "Design", design);
            sb.Append("\t}\n");
            sb.Append("\tBaseFeature\n\t{\n");
            Line(sb, 2, "Spec", spec);
            Line(sb, 2, "DevTime", "2");
            Line(sb, 2, "CodeArt", "1");
            sb.Append("\t\tSubmarkets [ \"1\"; \"1\"; \"1\" ]\n\t}\n");
            // The game loader requires a Features list, even an empty one.
            {
                sb.Append("\tFeatures\n\t[\n");
                foreach (ExtraFeature e in extras)
                {
                    sb.Append("\t\t{\n");
                    Line(sb, 3, "Name", e.Name);
                    Line(sb, 3, "Description", "Required when the operating system has " + e.OsFeature + ".");
                    Line(sb, 3, "Spec", spec);
                    Line(sb, 3, "DevTime", "0.1");
                    Line(sb, 3, "Level", "1");
                    Line(sb, 3, "CodeArt", "1");
                    sb.Append("\t\t\tSubmarkets [ \"1\"; \"1\"; \"1\" ]\n");
                    Line(sb, 3, "DependsOn", e.OsFeature);
                    Line(sb, 3, "Forced", "True");
                    sb.Append("\t\t}\n");
                }
                sb.Append("\t]\n");
            }
            sb.Append("}\n");
            return sb.ToString();
        }

        private static void Process(StringBuilder sb, List<Part> parts, string output)
        {
            var inputs = new List<string>();
            foreach (Part p in parts)
                if (p.Group == output) inputs.Add("\"" + p.Name + "\"");
            if (inputs.Count == 0) return;
            sb.Append("\t\t\t{\n\t\t\t\tInputs [ ").Append(string.Join("; ", inputs.ToArray())).Append(" ]\n");
            Line(sb, 4, "Output", output);
            sb.Append("\t\t\t}\n");
        }

        private static void Line(StringBuilder sb, int indent, string key, string value)
        {
            sb.Append('\t', indent).Append(key).Append(" \"").Append(value).Append("\"\n");
        }

        private static string Num(float v)
        {
            return v.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture);
        }
    }
}
