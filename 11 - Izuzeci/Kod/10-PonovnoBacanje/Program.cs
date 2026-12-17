// 10-PonovnoBacanje/Program.cs
try { Obrada.Nivo1(preserve: true); }
catch (Exception ex) { PrintMethods("throw;   ", ex); }

try { Obrada.Nivo1(preserve: false); }
catch (Exception ex) { PrintMethods("throw ex;", ex); }

static void PrintMethods(string label, Exception ex)
{
    var methods = ex.StackTrace!.Split('\n')
        .Select(line => line.Trim())
        .Where(line => line.StartsWith("at "))
        .Select(line => line[3..line.IndexOf('(')]);
    Console.WriteLine($"{label} {string.Join(" <- ", methods)}");
}

static class Obrada
{
    public static void Nivo1(bool preserve)
    {
        try
        {
            Nivo2();
        }
        catch (InvalidOperationException ex)
        {
            if (preserve) throw;
            else throw ex; // Namjerno: samo za demonstraciju razlike.
        }
    }

    static void Nivo2() => Nivo3();
    static void Nivo3() => throw new InvalidOperationException("x");
}
