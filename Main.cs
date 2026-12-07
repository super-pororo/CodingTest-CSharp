using System;
using System.Formats.Asn1;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;

class CodeingTest
{
    static void Main(string[] Args)
    {
        int[] array = {5, 9, 7, 10};
        int divisor = 5;
        Test test = new Test();
        int[] answer = test.solution(array, divisor);
        Console.WriteLine(string.Join(",",answer));
    }
}