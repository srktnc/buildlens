if (args.Length is < 1 or > 3)
{
    Console.Error.WriteLine("buildlens CURRENT.log [OUTPUT.html|OUTPUT.json|-] [PREVIOUS.log]"); return 2;
}
try
{
    var current = BuildReader.Parse(File.ReadLines(args[0]));
    var old = args.Length == 3 ? BuildReader.Parse(File.ReadLines(args[2])) : null;
    Output.Write(BuildReader.Compare(current, old), args.Length >= 2 ? args[1] : "-");
    return 0;
}
catch (Exception e) when (e is InvalidDataException or IOException or UnauthorizedAccessException or ArgumentException or OverflowException)
{
    Console.Error.WriteLine(e.Message); return 2;
}
