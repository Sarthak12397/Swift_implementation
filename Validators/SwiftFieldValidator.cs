using System.Text.RegularExpressions;

public static class SwiftFieldValidator
{
    private static readonly Regex BicRegex =
        new(@"^[A-Z]{4}[A-Z]{2}[A-Z0-9]{2}([A-Z0-9]{3})?$");

    public static bool IsValidBicFormat(string bic)
    {
        return BicRegex.IsMatch(bic);
    }

    public static bool IsValidIban(string iban)
    {
        iban = iban.Replace(" ", "").ToUpper();

        if (iban.Length < 15 || iban.Length > 34)
            return false;

        var rearranged = iban[4..] + iban[..4];

        var numeric = "";

        foreach (var c in rearranged)
        {
            if (char.IsLetter(c))
                numeric += (c - 'A' + 10).ToString();
            else
                numeric += c;
        }

        long remainder = 0;

        foreach (var digit in numeric)
        {
            remainder = (remainder * 10 + (digit - '0')) % 97;
        }

        return remainder == 1;
    }
}