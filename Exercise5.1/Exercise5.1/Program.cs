using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Exercise5._1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Random n_rnd = new Random();
            int number_of_value = n_rnd.Next(11); // tạo mảng có 0 -> 10 phần tử
            Console.WriteLine($"số phần tử trong mảng (tạo random): {number_of_value}");

            int[] a = new int[number_of_value];

            //tạo mảng ngẫu nhiên
            CreateArray(a, number_of_value);

            //câu 1
            Average(a);

            //câu 2
            ContainsValue(a);

            //câu 3
            FindIndex(a, number_of_value);

            //câu 4
            Console.WriteLine("\n4. remove a specific element (pick value from array randomly)");
            int[] a_after_remove = Remove(a);

            //câu 5
            MaxMin(a);

            //câu 6
            int[] a_reversed = ReverseArray(a);

            //câu 7
            FindDuplicates(a);

            //câu 8
            int[] a_unique = RemoveDuplicates(a);

        }

        static bool IsEmpty(int[] a, string message)
        {
            if (a == null || a.Length == 0)
            {
                Console.WriteLine(message);
                return true;
            }
            return false;
        }

        static void CreateArray(int[] a, int n)
        {
            Random rnd = new Random(n);
            for (int i = 0; i < a.Length; i++)
            {
                a[i] = rnd.Next(101); // 0..100
                Console.WriteLine($"a[{i}] = {a[i]}");
            }
        }

        //1.to calculate the average value of array elements.
        static void Average(int[] a)
        {
            float sum = 0;
            if (a.Length == 0)
            {
                Console.WriteLine("\n1. average = 0");
            }
            else
            {
                for (int i = 0; i < a.Length; i++)
                {
                    sum += a[i];
                }
                Console.WriteLine($"\n1. average = {sum / (float)a.Length}");
            }
        }

        //2.to test if an array contains a specific value.
        static void ContainsValue(int[] a)
        {
            Random random = new Random();
            int value = random.Next(0, 101);
            bool contain = false;
            Console.WriteLine($"\n2. contains a specific value (random): {value}?");

            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == value)
                {
                    contain = true;
                    break;
                }
            }

            if (contain == true) Console.WriteLine("yes");
            else Console.WriteLine("no");
        }

        //3.to find the index of an array element.
        static void FindIndex(int[] a, int number_of_value)
        {
            if (IsEmpty(a, "\n3. Array is empty.")) return;

            if (number_of_value > a.Length) number_of_value = a.Length;

            Random random = new Random();
            int randIndex = random.Next(number_of_value); 
            int find = a[randIndex];

            Console.WriteLine($"\n3. find the index of number: {find}");
            for (int i = 0; i < a.Length; i++)
            {
                if (a[i] == find)
                {
                    Console.WriteLine($"index = {i}");
                    break; // chỉ in vị trí đầu tiên
                }
            }
        }

        //4.to remove a specific element from an array.
        //không sửa mảng gốc; trả về mảng mới loại bỏ lần xuất hiện đầu tiên của 1 giá trị (chọn ngẫu nhiên từ mảng)
        static int[] Remove(int[] a)
        {
            if (IsEmpty(a, "Array is empty. Nothing to remove.")) return new int[0];

            // sao chép mảng để in "Before" và giữ nguyên mảng gốc
            int[] copy = new int[a.Length];
            for (int i = 0; i < a.Length; i++) copy[i] = a[i];

            Random random = new Random();
            int randIndex = random.Next(copy.Length);
            int value = copy[randIndex];

            Console.WriteLine($"[RemoveFirst] Randomly picked value: {value}");

            // tìm vị trí đầu tiên của value
            int firstIdx = -1;
            for (int i = 0; i < copy.Length; i++)
            {
                if (copy[i] == value) { firstIdx = i; break; }
            }
            if (firstIdx == -1)
            {
                Console.WriteLine("Value not found. Return unchanged copy.");
                return copy;
            }

            int[] result = new int[copy.Length - 1];
            int k = 0;
            for (int i = 0; i < copy.Length; i++)
            {
                if (i == firstIdx) continue;
                result[k++] = copy[i];
            }

            Console.WriteLine("After  :");
            for (int i = 0; i < result.Length; i++)
            {
                Console.WriteLine($"a[{i}] = {result[i]}");
            }
            return result;
        }

        //5.to find the maximum and minimum value of an array.
        static void MaxMin(int[] a)
        {
            if (IsEmpty(a, "\n5. array is empty")) return;

            int min = a[0];
            int max = a[0];
            for (int i = 1; i < a.Length; i++)
            {
                if (a[i] < min) min = a[i];
                if (a[i] > max) max = a[i];
            }
            Console.WriteLine($"\n5. min = {min}, max = {max}");
        }

        //6.to reverse an array of integer values.
        static int[] ReverseArray(int[] a)
        {
            if (IsEmpty(a, "\n6. reverse array: array is empty")) return new int[0];

            int n = a.Length;
            int[] b = new int[n];
            for (int i = 0; i < n; i++)
            {
                b[i] = a[n - 1 - i];
            }

            Console.WriteLine("\n6. reverse array");
            Console.WriteLine("before: " + string.Join(", ", a));
            Console.WriteLine("after : " + string.Join(", ", b));
            return b;
        }

        //7.to find duplicate values in an array of values. (in mỗi giá trị trùng lặp 1 lần)
        static void FindDuplicates(int[] a)
        {
            Console.WriteLine("\n7. duplicate values:");
            if (IsEmpty(a, "none (array is empty)")) return;

            bool any = false;
            for (int i = 0; i < a.Length; i++)
            {
                bool seenBefore = false;
                for (int k = 0; k < i; k++)
                    if (a[k] == a[i]) { seenBefore = true; break; }
                if (seenBefore) continue;

                bool appearsAgain = false;
                for (int j = i + 1; j < a.Length; j++)
                    if (a[j] == a[i]) { appearsAgain = true; break; }

                if (appearsAgain)
                {
                    Console.WriteLine(a[i]);
                    any = true;
                }
            }
            if (!any) Console.WriteLine("none");
        }

        //8.to remove duplicate elements from an array. (giữ lần đầu, giữ thứ tự)
        static int[] RemoveDuplicates(int[] a)
        {
            if (IsEmpty(a, "\n8. remove duplicates: array is empty")) return new int[0];

            // đếm unique
            int uniqueCount = 0;
            for (int i = 0; i < a.Length; i++)
            {
                bool appearedBefore = false;
                for (int j = 0; j < i; j++)
                {
                    if (a[j] == a[i]) { appearedBefore = true; break; }
                }
                if (!appearedBefore) uniqueCount++;
            }

            // dựng mảng unique
            int[] unique = new int[uniqueCount];
            int idx = 0;
            for (int i = 0; i < a.Length; i++)
            {
                bool appearedBefore = false;
                for (int j = 0; j < i; j++)
                {
                    if (a[j] == a[i]) { appearedBefore = true; break; }
                }
                if (!appearedBefore) unique[idx++] = a[i];
            }

            Console.WriteLine("\n8. remove duplicates");
            Console.WriteLine("before: " + string.Join(", ", a));
            Console.WriteLine("after : " + string.Join(", ", unique));
            return unique;
        }

    }
}
