using System;
using System.Formats.Asn1;
using System.Text.Json;
using System.Collections.Generic;

class Program
{
    //노란색신호등
    //int [,] signals = {{2, 1, 2}, {5, 1, 1}};
    //int [,] signals = {{2, 3, 2}, {3, 1, 3}, {2, 1, 1}};
    //int [,] signals = {{3, 3, 3}, {5, 4, 2}, {2, 1, 2}};
    public static int solution(int[,] signals)
    {
        int answer = 0;
        // 1. 신호등에 몇개인지 구해서 n에 넣는다
        int n = signals.GetLength(0);
        
        // 2. 전체 신호등의 lcm을 구한다, 신호등 중 min_cycle도 찾는다.
        int lcm =1 ;
        int minCycle = signals[0,0] + signals[0,1] + signals[0,2];
        int minSignal = 0;

        for (int i = 0; i < n; i ++)
        {
            int cycle = signals[i,0] + signals[i,1] + signals[i,2];
            if (cycle < minCycle)
            {
                minCycle = cycle;
                minSignal = i;
            }
            lcm = GetLCM(lcm, cycle);
        }
        
        // 3. 신호등의 수량만큼 List를 만든다
        List<List<bool>> lists = new List<List<bool>>();

        for (int i = 0; i < n; i++)
        {
            lists.Add(new List<bool>());
        }
        // 4. 신호등이 노란색이 아니면 그 시간만큼 List에 false를 노란색이면 true를 넣는다  
        while (true)
        {
            for (int row = 0; row < n; row++)  // 신호등의 갯수만큼 반봅
            {
                for (int column = 0; column < 3; column++)
                // 신호등 색상구분 0 or 2 면 false, 1이면 true, 그런데 숫자만큼 넣어야 함
                {
                    if (column == 0 || column == 2)
                    {
                        for (int i = 0; i < signals[row,column]; i++)
                        {
                            lists[row].Add(false);
                        }
                    }
                    else
                    {
                        for (int i = 0; i < signals[row,column]; i++)
                        {
                            lists[row].Add(true);
                        }
                    }
                }
            }
            if (lists[minSignal].Count > lcm)  // cycle가 가장 짧은걸 lcm만큼 만들어야 함 수정바람
            {
                break;
            }
        }
        foreach (List<bool> i in lists)
        {
            for (int idx = 0; idx < i.Count; idx++)
            {
               Console.Write($"[{idx}:{i[idx]}], ");
            }
            Console.Write($"\n");
        }

        // 5. time을 0부터 시작한다
        for (int idx = 0; idx < lists[minSignal].Count; idx++)
        {
            //어떤 함수를 실행한다. 이 함수는 true 또는 false를 리턴하며 true일 경우 그 옆의 신호로 이동해 다시 자기를 호출한다
            bool result = SomeFunc(n, 0, idx, lists);
            if (result == true)
            {
                Console.WriteLine($"{idx}");
                answer = idx + 1;
                break;
            }
        }

        // 6. 전체 List가 true인 지점의 time+1을 answer에 넣는다
        // 위에서 한번에 처리

        // 7. time > lcm 일 경우 answer 에 -1을 넣는다
        if (answer == 0)
        {
            answer = -1;
        }
        return answer;
    }
    private static bool SomeFunc(int n, int signal, int idx, List<List<bool>> lists)
    {
        if (signal == n)
        {
            return true;
        }
        else if (lists[signal][idx] == true)
        {
            signal += 1;
            return SomeFunc(n, signal, idx, lists);
        }
        else
        {
            return false;
        }    
    }

    private static int GetGCD(int A, int B)
    {
        while (B != 0)
        {
            int r = A % B;
            A = B;
            B = r;
        }
        return A;
    }

    private static int GetLCM(int A, int B)
    {
        // LCM = (A * B) / GCD
        int lcm = A / GetGCD(A, B) * B;
        return lcm;
    }

    private static void Print(object obj)
    {
        Console.WriteLine(JsonSerializer.Serialize(obj));
    }

    static void Print<T>(IEnumerable<T> items)
    {
        Console.WriteLine($"[{string.Join(", ", items)}]");
    }
    static void Print<T>(IEnumerable<IEnumerable<T>> list2D)
    {
        var rows = list2D.Select(row => $"[{string.Join(", ", row)}]");
        Console.WriteLine($"[{string.Join(", ", rows)}]");
    }
}