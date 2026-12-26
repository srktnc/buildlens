var current = BuildReader.Parse(["Used Assets and files", "1 MB Assets/Old.png", "Used Assets and files", "1,5 mb 50.0% Assets/Test Image.png", "512 KiB 25% Assets/Test Image.png", "--", "1 mb Other"]);
if (current.Single().Value != 2097152) throw new Exception("Latest build or units");
var delta = BuildReader.Compare(current, new() { { "Assets/gone.wav", 1024 } });
if (!delta.Compared || delta.Items.Length != 2 || delta.Items[0].Group != "Textures" || delta.Items[1].Bytes != 0 || delta.Items[1].Previous != 1024) throw new Exception("Delta");
try { BuildReader.Parse(["not a build"]); throw new Exception("Invalid input"); } catch (InvalidDataException) { }
Console.WriteLine("BuildLens checks passed");
