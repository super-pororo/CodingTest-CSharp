using System;
using System.Formats.Asn1;
using System.Text.Json;
using System.Collections.Generic;
using System.Linq;

class Test
{
    // 나누어떨어짐
    public int[] solution(int[] array, int divisor)
    {
        int[] answer = array.Where(x => x % divisor == 0)
                            .OrderBy(x => x)
                            .ToArray();
        if (answer.Length == 0)
        {
            answer = new int[] {-1};
        }
        return answer;
    }
}