using System;

// Thông tin sinh viên
Console.WriteLine("Duong Xuan Phu - 22115053122330\n");

// ===== BÀI 1: CHUẨN HÓA HỌ TÊN =====
Console.WriteLine("========== BÀI 1: CHUẨN HÓA HỌ TÊN ==========");
Console.WriteLine("Duong Xuan Phu - 22115053122330");
Console.Write("Nhập họ và tên: ");
string hoten1 = Console.ReadLine();
if (string.IsNullOrWhiteSpace(hoten1))
{
    Console.WriteLine("Lỗi: Họ tên không được để trống!");
}
else
{
    hoten1 = hoten1.Trim();
    string kq = "";
    string[] arr = hoten1.Split(' ', StringSplitOptions.RemoveEmptyEntries);
    foreach (string tu in arr)
    {
        string s = tu.ToLower();
        kq += char.ToUpper(s[0]) + s.Substring(1) + " ";
    }
    Console.WriteLine("Họ tên sau khi chuẩn hóa: " + kq.Trim());
}

// ===== BÀI 2: ĐẾM SỐ TỪ =====
Console.WriteLine();
Console.WriteLine("========== BÀI 2: ĐẾM SỐ TỪ ==========");
Console.WriteLine("Duong Xuan Phu - 22115053122330");
Console.Write("Nhập chuỗi bất kỳ: ");
string chuoi2 = Console.ReadLine();
int dem2 = 0;
if (chuoi2 != null)
{
    string[] arr2 = chuoi2.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
    dem2 = arr2.Length;
}
Console.WriteLine("Số từ trong chuỗi: " + dem2);

// ===== BÀI 3: KIỂM TRA CHUỖI ĐỐI XỨNG =====
Console.WriteLine();
Console.WriteLine("========== BÀI 3: KIỂM TRA CHUỖI ĐỐI XỨNG ==========");
Console.WriteLine("Duong Xuan Phu - 22115053122330");
Console.Write("Nhập chuỗi cần kiểm tra: ");
string chuoi3 = Console.ReadLine();
bool dx = false;
if (chuoi3 != null)
{
    string s = chuoi3.Replace(" ", "").ToLower();
    int l = 0, r = s.Length - 1;
    dx = true;
    while (l < r)
    {
        if (s[l] != s[r])
        {
            dx = false;
            break;
        }
        l++;
        r--;
    }
}
if (dx)
    Console.WriteLine("Chuỗi \"" + chuoi3 + "\" là chuỗi đối xứng.");
else
    Console.WriteLine("Chuỗi \"" + chuoi3 + "\" không phải chuỗi đối xứng.");

// ===== BÀI 4: TÍNH TỔNG MẢNG SỐ NGUYÊN =====
Console.WriteLine();
Console.WriteLine("========== BÀI 4: TÍNH TỔNG MẢNG SỐ NGUYÊN ==========");
Console.WriteLine("Duong Xuan Phu - 22115053122330");
Console.Write("Nhập số phần tử n: ");
int n4 = int.Parse(Console.ReadLine());
int[] a4 = new int[n4];
for (int i = 0; i < n4; i++)
{
    Console.Write($"Nhập phần tử [{i}]: ");
    a4[i] = int.Parse(Console.ReadLine());
}
int tong4 = 0;
if (a4 == null)
    Console.WriteLine("Lỗi: Mảng chưa được khởi tạo!");
else
{
    for (int i = 0; i < a4.Length; i++)
        tong4 += a4[i];
    Console.WriteLine("Tổng các phần tử trong mảng: " + tong4);
}

// ===== BÀI 5: TÌM GIÁ TRỊ LỚN NHẤT =====
Console.WriteLine();
Console.WriteLine("========== BÀI 5: TÌM GIÁ TRỊ LỚN NHẤT ==========");
Console.WriteLine("Duong Xuan Phu - 22115053122330");
if (a4 == null || a4.Length == 0)
    Console.WriteLine("Lỗi: Mảng rỗng hoặc null!");
else
{
    int max5 = a4[0];
    for (int i = 1; i < a4.Length; i++)
        if (a4[i] > max5) max5 = a4[i];
    Console.WriteLine("Giá trị lớn nhất trong mảng: " + max5);
}

// ===== BÀI 6: ĐẾM SỐ PHẦN TỬ CHẴN =====
Console.WriteLine();
Console.WriteLine("========== BÀI 6: ĐẾM SỐ PHẦN TỬ CHẴN ==========");
Console.WriteLine("Duong Xuan Phu - 22115053122330");
int dem6 = 0;
if (a4 != null)
{
    for (int i = 0; i < a4.Length; i++)
        if (a4[i] % 2 == 0) dem6++;
}
Console.WriteLine("Số phần tử chẵn trong mảng: " + dem6);

// ===== BÀI 7: TÁCH HỌ TÊN THÀNH MẢNG =====
Console.WriteLine();
Console.WriteLine("========== BÀI 7: TÁCH HỌ TÊN THÀNH MẢNG ==========");
Console.WriteLine("Duong Xuan Phu - 22115053122330");
Console.Write("Nhập họ tên: ");
string hoten7 = Console.ReadLine();
if (hoten7 == null)
    Console.WriteLine("Lỗi: Chuỗi null, không thể tách!");
else
{
    string[] arr7 = hoten7.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (arr7 == null || arr7.Length == 0)
        Console.WriteLine("Mảng rỗng!");
    else
    {
        Console.WriteLine("Các từ trong họ tên:");
        for (int i = 0; i < arr7.Length; i++)
            Console.WriteLine($"  Từ {i + 1}: {arr7[i]}");
    }
}

// ===== BÀI 8: TÌM TỪ DÀI NHẤT =====
Console.WriteLine();
Console.WriteLine("========== BÀI 8: TÌM TỪ DÀI NHẤT ==========");
Console.WriteLine("Duong Xuan Phu - 22115053122330");
Console.Write("Nhập một câu: ");
string cau8 = Console.ReadLine();
if (cau8 == null)
    Console.WriteLine("Lỗi: Chuỗi null hoặc rỗng!");
else
{
    string[] arr8 = cau8.Trim().Split(' ', StringSplitOptions.RemoveEmptyEntries);
    if (arr8.Length == 0)
        Console.WriteLine("Lỗi: Chuỗi null hoặc rỗng!");
    else
    {
        string dai = arr8[0];
        for (int i = 1; i < arr8.Length; i++)
            if (arr8[i].Length > dai.Length) dai = arr8[i];
        Console.WriteLine($"Từ dài nhất: \"{dai}\" (độ dài: {dai.Length})");
    }
}

// ===== BÀI 9: ĐẾM SỐ CHUỖI KHÁC NULL =====
Console.WriteLine();
Console.WriteLine("========== BÀI 9: ĐẾM SỐ CHUỖI KHÁC NULL ==========");
Console.WriteLine("Duong Xuan Phu - 22115053122330");
string[] arr9 = new string[] { "Hello", null, "World", "", "C#", null, "Programming" };
int dem9 = 0;
for (int i = 0; i < arr9.Length; i++)
    if (!string.IsNullOrEmpty(arr9[i])) dem9++;
Console.WriteLine("Mảng chuỗi: [\"Hello\", null, \"World\", \"\", \"C#\", null, \"Programming\"]");
Console.WriteLine("Số chuỗi khác null và khác rỗng: " + dem9);
