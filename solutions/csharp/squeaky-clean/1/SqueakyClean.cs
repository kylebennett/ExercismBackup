using System;
using System.Text;

public static class Identifier
{
    public static string Clean(string identifier)
    {
        StringBuilder builder = new StringBuilder();
        var chars = identifier.ToCharArray();

        for(var i = 0; i < chars.Length; i++)
        {
            var c = chars[i];

            switch (c)
            {
                case ' ':
                    builder.Append('_');
                    break;
                case '\0':
                    builder.Append("CTRL");
                    break;
                case '-':
                    builder.Append(chars[i + 1].ToString().ToUpper());
                    i++;
                    break;
                default:
                {
                    if (!char.IsLetter(c) || char.IsBetween(c, 'α', 'ω'))
                    {
                        //Do Nothing
                    }
                    else
                    {
                        builder.Append(c);
                    }

                    break;
                }
            }
        }
        
        return builder.ToString();
    }
}
