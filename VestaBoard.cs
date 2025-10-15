using System;
using System.Text.Json;

public class VestaBoard
{
char[] vestaLetterArray = new char[]
{
    ' ', // 0 - Blank
    'A', // 1
    'B', // 2
    'C', // 3
    'D', // 4
    'E', // 5
    'F', // 6
    'G', // 7
    'H', // 8
    'I', // 9
    'J', // 10
    'K', // 11
    'L', // 12
    'M', // 13
    'N', // 14
    'O', // 15
    'P', // 16
    'Q', // 17
    'R', // 18
    'S', // 19
    'T', // 20
    'U', // 21
    'V', // 22
    'W', // 23
    'X', // 24
    'Y', // 25
    'Z', // 26

    '1', // 27
    '2', // 28
    '3', // 29
    '4', // 30
    '5', // 31
    '6', // 32
    '7', // 33
    '8', // 34
    '9', // 35
    '0', // 36

    '!', // 37
    '@', // 38
    '#', // 39
    '$', // 40
    '(', // 41
    ')', // 42
    '|', // 43
    '-', // 44
    '|', // 45
    '+', // 46
    '&', // 47
    '=', // 48
    ';', // 49
    ':', // 50
    ' ', // 51
    '\'', // 52
    '"', // 53
    '%', // 54
    ',', // 55
    '.', // 56
    '|', // 57
    '|', // 58
    '/', // 59
    '?', // 60
    '°', // 61
    '♥', // 62
};


    
    int[][] vestaBord = new int[6][]
    {
        new int[22]{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
        new int[22]{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
        new int[22]{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
        new int[22]{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
        new int[22]{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
        new int[22]{0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0},
    };

    string url = "http://192.168.42.2:7000/local-api/message";

    public async Task Main()
    {
        string text = "";

        Console.Write("Push: ");
        text += Console.ReadLine();
        await WriteToVestaBoard(text);

        // for (int i = 0; i < vestaLetterArray.Length; i++)
        // {
        //     Console.WriteLine($"{vestaLetterArray[i]}, {i}");
        // }
    }

    async Task WriteToVestaBoard(string text)
    {
        int index = 0;
        int line = 0;
        foreach (char character in text)
        {
            int VestaCharInt = 0;
            if (index >= 22)
            {
                index = 0;
                line++;
                if (line >= 6) line = 0;
            }
            for (int x = 0; x < vestaLetterArray.Length; x++)
            {
                if (char.ToUpper(character) == vestaLetterArray[x])
                {
                    VestaCharInt = x;
                    Console.WriteLine(char.ToUpper(character) + ", " + x);
                }
            }

            vestaBord[line][index] = VestaCharInt;
            index++;
        }
        HttpClient client = new HttpClient();
        client.BaseAddress = new Uri(url);
        client.DefaultRequestHeaders.Add("X-Vestaboard-Local-Api-Key", "NTIwMDBkNjctOTQ0My00NjJkLTg4NjItZWQyMmM3ZmNjODkw");
        var content = new StringContent(JsonSerializer.Serialize(vestaBord));
        var response = await client.PostAsync(url, content);

        Console.WriteLine(await response.Content.ReadAsStringAsync());
    }
}