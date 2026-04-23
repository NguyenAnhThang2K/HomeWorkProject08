using System;
using System.Text;
// Thiết lập mã hóa để hiển thị và nhập tiếng Việt không bị lỗi font
Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

// Phần 1: Thao tác cơ bản (Làm quen)

// Bài 1. Nhập và Xuất
Console.Write("Nhập số lượng phần tử n = ");
int n;
while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
{
    Console.Write("Vui lòng nhập n là một số nguyên dương: ");
}

int[] arr = new int[n];
for (int i = 0; i < n; i++)
{
    Console.Write($"Nhập phần tử thứ {i + 1}: ");
    while (!int.TryParse(Console.ReadLine(), out arr[i]))
    {
        Console.Write($"Giá trị không hợp lệ. Nhập lại phần tử thứ {i + 1}: ");
    }
}

// In mảng theo chiều xuôi
Console.WriteLine("\n--- Kết quả ---");
Console.Write("Mảng theo chiều xuôi: ");
for (int i = 0; i < n; i++)
{
    Console.Write(arr[i] + " ");
}
Console.WriteLine();

// In mảng theo chiều ngược
Console.Write("Mảng theo chiều ngược lại: ");
for (int i = n - 1; i >= 0; i--)
{
    Console.Write(arr[i] + " ");
}
Console.WriteLine();

// Bài 2. Tính toán: Tổng và Trung bình cộng
int sum = 0;
int max = arr[0];
int min = arr[0];

// Bài 3. Tìm kiếm: Giá trị Max và Min
for (int i = 0; i < n; i++)
{
    sum += arr[i];
    if (arr[i] > max)
    {
        max = arr[i];
    }
    if (arr[i] < min)
    {
        min = arr[i];
    }
}

double average = (double)sum / n;

Console.WriteLine($"Tổng các phần tử trong mảng: {sum}");
Console.WriteLine($"Trung bình cộng các phần tử trong mảng: {average:F2}");
Console.WriteLine($"Giá trị lớn nhất (Max) trong mảng: {max}");
Console.WriteLine($"Giá trị nhỏ nhất (Min) trong mảng: {min}");

// Phần 2: Xử lý logic (Trung cấp)

// Bài 4: Đếm phần tử
int countEven = 0;
int countOdd = 0;
int countPrime = 0;

for (int i = 0; i < n; i++)
{
    // Đếm chẵn lẻ
    if (arr[i] % 2 == 0) countEven++;
    else countOdd++;

    // Đếm số nguyên tố
    if (IsPrime(arr[i])) countPrime++;
}

Console.WriteLine($"Số lượng số chẵn: {countEven}");
Console.WriteLine($"Số lượng số lẻ: {countOdd}");
Console.WriteLine($"Số lượng số nguyên tố: {countPrime}");

// Bài 5: Sắp xếp mảng (Bubble Sort)
for (int i = 0; i < n - 1; i++)
{
    for (int j = 0; j < n - i - 1; j++)
    {
        if (arr[j] > arr[j + 1])
        {
            // Hoán đổi
            int temp = arr[j];
            arr[j] = arr[j + 1];
            arr[j + 1] = temp;
        }
    }
}

Console.Write("Mảng sau khi sắp xếp tăng dần: ");
foreach (int item in arr) Console.Write(item + " ");
Console.WriteLine();

// Bài 6: Tìm kiếm vị trí của x
Console.Write("\nNhập giá trị x cần tìm: ");
int x;
while (!int.TryParse(Console.ReadLine(), out x))
{
    Console.Write("Vui lòng nhập một số nguyên: ");
}

bool found = false;
Console.Write($"Vị trí của {x} trong mảng: ");
for (int i = 0; i < n; i++)
{
    if (arr[i] == x)
    {
        Console.Write(i + " ");
        found = true;
    }
}

if (!found)
{
    Console.Write("Không tìm thấy x trong mảng.");
}
Console.WriteLine();

// Phần 3: Biến đổi mảng (Nâng cao)

// Bài 7: Xóa phần tử tại vị trí k
Console.Write("\nNhập vị trí k cần xóa (0 đến " + (n - 1) + "): ");
int kDelete;
while (!int.TryParse(Console.ReadLine(), out kDelete) || kDelete < 0 || kDelete >= n)
{
    Console.Write("Vị trí không hợp lệ. Nhập lại k: ");
}

for (int i = kDelete; i < n - 1; i++)
{
    arr[i] = arr[i + 1];
}
n--; 
Array.Resize(ref arr, n); 

Console.Write("Mảng sau khi xóa: ");
foreach (int item in arr) Console.Write(item + " ");
Console.WriteLine();

// Bài 8: Chèn phần tử v vào vị trí k
Console.Write("\nNhập giá trị v cần chèn: ");
int vInsert;
while (!int.TryParse(Console.ReadLine(), out vInsert))
{
    Console.Write("Vui lòng nhập một số nguyên: ");
}

Console.Write("Nhập vị trí k cần chèn (0 đến " + n + "): ");
int kInsert;
while (!int.TryParse(Console.ReadLine(), out kInsert) || kInsert < 0 || kInsert > n)
{
    Console.Write("Vị trí không hợp lệ. Nhập lại k: ");
}

n++;
Array.Resize(ref arr, n);
for (int i = n - 1; i > kInsert; i--)
{
    arr[i] = arr[i - 1];
}
arr[kInsert] = vInsert;

Console.Write("Mảng sau khi chèn: ");
foreach (int item in arr) Console.Write(item + " ");
Console.WriteLine();

// Bài 9: Tần suất xuất hiện
Console.WriteLine("\nTần suất xuất hiện của các phần tử:");
bool[] visited = new bool[n];
for (int i = 0; i < n; i++)
{
    if (visited[i]) continue;

    int count = 1;
    for (int j = i + 1; j < n; j++)
    {
        if (arr[i] == arr[j])
        {
            count++;
            visited[j] = true;
        }
    }
    Console.WriteLine($"- Phần tử {arr[i]} xuất hiện {count} lần");
}

// Hàm kiểm tra số nguyên tố
static bool IsPrime(int number)
{
    if (number < 2) return false;
    for (int i = 2; i <= Math.Sqrt(number); i++)
    {
        if (number % i == 0) return false;
    }
    return true;
}


