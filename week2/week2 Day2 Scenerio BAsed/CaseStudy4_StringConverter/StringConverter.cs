using System;
class StringConverter
{
    public string uppercase;
    public string lowercase;
    public string title_case;


    public string ConvertString(string input)
    {
        return input.ToUpper();
    }

    public string ConvertString(string input,bool toLower)
    {
        if (toLower)
        {
            return input.ToUpper();
        }
        return input;
    }

    public string ConvertString(string input,int toTitleCase)
    {
        if (string.IsNullOrEmpty(input))
        {
            return input;
        }

        string[] words = input.ToLower().Split(' ');;
        for(int i = 0; i < words.Length; i++)
        {
            if(words[i].Length > 0)
            {
                words[i] = char.ToUpper(words[i][0]) + words[i].Substring(1);
            }

            
        }
        return string.Join(" ", words);
    }


}