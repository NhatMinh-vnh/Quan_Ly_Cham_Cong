// File: Program.cs
// File: Program.cs
using System;
using System.Collections.Generic;
using System.IO; // <--- THEM DONG NAY: Thu vien cho viec doc/ghi file
using System.Text.Json; // <--- THEM DONG NAY: Thu vien cho viec xu ly JSON
namespace QuanLyChamCong
{
    class Program
    {
        // Day la "kho chua" cua chung ta.
        // No la mot danh sach (List) co the chua nhieu doi tuong AttendanceRecord.
        // 'static' de bien nay co the duoc su dung trong toan bo class Program.
        static List<AttendanceRecord> danhSachChamCong = new List<AttendanceRecord>();

        // Ham Main la "cong vao" cua chuong trinh. Moi thu bat dau tu day.
        static void Main(string[] args)
        {
            // Vong lap vo han de hien thi menu lien tuc cho den khi nguoi dung chon thoat.
            while (true)
            {
                Console.WriteLine("\n--- CHUONG TRINH QUAN LY CHAM CONG ---");
                Console.WriteLine("1. Nhap du lieu cham cong");
                Console.WriteLine("2. Hien thi so ngay cong va tong cong");
                Console.WriteLine("3. Ghi bao cao ra file JSON");
                Console.WriteLine("4. Doc du lieu tu file JSON");
                Console.WriteLine("5. Tim nhan vien co cong cao nhat");
                Console.WriteLine("0. Thoat chuong trinh");
                Console.Write("Moi ban chon chuc nang: ");

                string choice = Console.ReadLine();

                // Su dung 'switch' de re nhanh chuong trinh tuy theo lua chon cua nguoi dung.
                switch (choice)
                {
                    case "1":
                        NhapDuLieuChamCong();
                        break;
                    case "2":
                        // Thay the dong cu
                        TinhToanVaXuatBaoCao();
                        break;
                    case "3":
                        // Thay the dong cu
                        GhiBaoCaoRaFile();
                        break;
                    case "4":
                        // Thay the dong cu
                        DocDuLieuTuFile();
                        break;
                    case "5":
                        TimNhanVienCongCaoNhat();
                        break;
                    case "0":
                        // Khi chon 0, ham Main se ket thuc, dong nghia voi viec thoat chuong trinh.
                        Console.WriteLine("Da thoat chuong trinh.");
                        return;
                    default:
                        // Truong hop nguoi dung nhap mot so khong hop le.
                        Console.WriteLine("Lua chon khong hop le. Vui long chon lai.");
                        break;
                }
            }
        }

        // --- DINH NGHIA CAC HAM CHUC NANG ---

        // Chuc nang so 1: Nhap du lieu
        static void NhapDuLieuChamCong()
        {
            Console.WriteLine("\n--- NHAP DU LIEU CHAM CONG MOI ---");

            // 1. Tao mot doi tuong 'trong' tu ban thiet ke.
            var newRecord = new AttendanceRecord();

            // 2. Lay thong tin Ma Nhan Vien
            Console.Write("Nhap Ma Nhan Vien (vi du: NV001): ");
            newRecord.EmployeeId = Console.ReadLine();

            // 3. Lay thong tin Ngay Cham Cong (co xu ly loi)
            while (true) // Lap di lap lai cho den khi co du lieu dung
            {
                Console.Write("Nhap Ngay Cham Cong (dinh dang yyyy-MM-dd): ");
                string dateInput = Console.ReadLine();
                // Su dung DateTime.TryParse de kiem tra tinh hop le
                if (DateTime.TryParse(dateInput, out DateTime parsedDate))
                {
                    newRecord.Date = parsedDate; // Gan gia tri neu dung
                    break; // Thoat khoi vong lap
                }
                else
                {
                    // Thong bao loi va vong lap se chay lai de yeu cau nhap lai
                    Console.WriteLine("Dinh dang ngay khong hop le. Vui long nhap lai.");
                }
            }

            // 4. Lay thong tin So Gio Lam (co xu ly loi)
            while (true)
            {
                Console.Write("Nhap So Gio Lam Viec: ");
                string hoursInput = Console.ReadLine();
                // Su dung double.TryParse de kiem tra
                if (double.TryParse(hoursInput, out double parsedHours))
                {
                    newRecord.HoursWorked = parsedHours;
                    break;
                }
                else
                {
                    Console.WriteLine("So gio lam khong hop le. Vui long nhap mot con so.");
                }
            }

            // 5. Them ban ghi moi vao "kho chua"
            danhSachChamCong.Add(newRecord);

            Console.WriteLine("=> Da them ban ghi cham cong thanh cong!");
        }
        static void TinhToanVaXuatBaoCao()
        {
            Console.WriteLine("\n--- BAO CAO TONG HOP CONG ---");

            // Kiem tra xem "kho chua" co du lieu hay khong
            if (danhSachChamCong.Count == 0)
            {
                Console.WriteLine("Chua co du lieu cham cong nao de thong ke.");
                return; // Thoat khoi ham neu khong co gi de lam
            }

            // Su dung LINQ de nhom cac ban ghi theo Ma Nhan Vien va tinh toan
            var baoCao = danhSachChamCong
                .GroupBy(record => record.EmployeeId)
                .Select(group => new
                {
                    MaNhanVien = group.Key,
                    SoNgayCong = group.Count(),
                    TongGioLam = group.Sum(record => record.HoursWorked)
                });
            // (Tiep theo ben trong ham TinhToanVaXuatBaoCao)

            // Hien thi ket qua ra man hinh
            Console.WriteLine("-------------------------------------------------");
            // Su dung dinh dang chuoi de can chinh cac cot cho dep
            Console.WriteLine("{0,-15} | {1,-15} | {2,-15}", "Ma Nhan Vien", "So Ngay Cong", "Tong Gio Lam");
            Console.WriteLine("-------------------------------------------------");

            // Lap qua tung ket qua trong bien 'baoCao' de in ra tung dong
            foreach (var ketQua in baoCao)
            {
                Console.WriteLine("{0,-15} | {1,-15} | {2,-15}", ketQua.MaNhanVien, ketQua.SoNgayCong, ketQua.TongGioLam);
            }
            Console.WriteLine("-------------------------------------------------");
        }
        // Dat doan code nay vao ben trong class Program
        static void GhiBaoCaoRaFile()
        {
            Console.WriteLine("\n--- GHI BAO CAO RA FILE JSON ---");

            // 1. Kiem tra xem co du lieu de ghi khong
            if (danhSachChamCong.Count == 0)
            {
                Console.WriteLine("Chua co du lieu cham cong nao de ghi ra file.");
                return;
            }

            // 2. Lay du lieu bao cao (giong het ham TinhToanVaXuatBaoCao)
            var baoCao = danhSachChamCong
    .GroupBy(record => record.EmployeeId)
    // THAY DOI DONG NAY: Su dung 'new ReportEntry' thay vi 'new' an danh
    .Select(group => new ReportEntry
    {
        MaNhanVien = group.Key,
        SoNgayCong = group.Count(),
        TongGioLam = group.Sum(record => record.HoursWorked)
    });

            // 3. Serialize doi tuong 'baoCao' thanh chuoi JSON
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(baoCao, options);

            // 4. Ghi chuoi JSON vao file (co xu ly loi)
            try
            {
                File.WriteAllText("report.json", jsonString);
                // Path.GetFullPath se tra ve duong dan day du cua file
                Console.WriteLine($"=> Da ghi bao cao thanh cong vao file: {Path.GetFullPath("report.json")}");
            }
            catch (Exception ex)
            {
                // Bat cac loi co the xay ra khi ghi file (vi du: o cung day, khong co quyen ghi)
                Console.WriteLine($"Da co loi xay ra khi ghi file: {ex.Message}");
            }
        }
        // Dat doan code nay vao ben trong class Program
        static void DocDuLieuTuFile()
        {
            Console.WriteLine("\n--- DOC DU LIEU BAO CAO TU FILE ---");
            string filePath = "report.json";

            // 1. Kiem tra xem file co ton tai khong
            if (!File.Exists(filePath))
            {
                Console.WriteLine($"File bao cao '{filePath}' khong ton tai.");
                Console.WriteLine("Vui long chay chuc nang 'Ghi bao cao ra file' truoc.");
                return;
            }

            try
            {
                // 2. Doc toan bo noi dung van ban tu file
                string jsonString = File.ReadAllText(filePath);

                // 3. Deserialize chuoi JSON thanh mot danh sach cac doi tuong ReportEntry
                var baoCaoDaDoc = JsonSerializer.Deserialize<List<ReportEntry>>(jsonString);

                // 4. Kiem tra va hien thi du lieu da doc
                if (baoCaoDaDoc != null && baoCaoDaDoc.Count > 0)
                {
                    Console.WriteLine("=> Da doc du lieu thanh cong:");
                    Console.WriteLine("-------------------------------------------------");
                    Console.WriteLine("{0,-15} | {1,-15} | {2,-15}", "Ma Nhan Vien", "So Ngay Cong", "Tong Gio Lam");
                    Console.WriteLine("-------------------------------------------------");

                    foreach (var entry in baoCaoDaDoc)
                    {
                        Console.WriteLine("{0,-15} | {1,-15} | {2,-15}", entry.MaNhanVien, entry.SoNgayCong, entry.TongGioLam);
                    }
                    Console.WriteLine("-------------------------------------------------");
                }
                else
                {
                    Console.WriteLine("File bao cao rong hoac co dinh dang khong dung.");
                }
            }
            catch (Exception ex)
            {
                // Bat cac loi co the xay ra khi doc file hoac khi phan tich JSON
                // Vi du: file JSON bi loi cau truc.
                Console.WriteLine($"Da co loi xay ra: {ex.Message}");
            }
        }
        // Dat doan code nay vao ben trong class Program
        static void TimNhanVienCongCaoNhat()
        {
            Console.WriteLine("\n--- TIM NHAN VIEN CO TONG GIO LAM CAO NHAT ---");

            // 1. Kiem tra xem co du lieu khong
            if (danhSachChamCong.Count == 0)
            {
                Console.WriteLine("Chua co du lieu cham cong nao de phan tich.");
                return;
            }

            // 2. Tinh toan du lieu tong hop (su dung lai class ReportEntry)
            var baoCao = danhSachChamCong
                .GroupBy(record => record.EmployeeId)
                .Select(group => new ReportEntry
                {
                    MaNhanVien = group.Key,
                    SoNgayCong = group.Count(),
                    TongGioLam = group.Sum(record => record.HoursWorked)
                });

            // 3. Sap xep va tim nguoi cao nhat
            var topEmployee = baoCao.OrderByDescending(entry => entry.TongGioLam).FirstOrDefault();

            // 4. Hien thi ket qua
            if (topEmployee != null)
            {
                Console.WriteLine("=> Nhan vien co so gio lam cao nhat la:");
                Console.WriteLine($"   Ma Nhan Vien: {topEmployee.MaNhanVien}");
                Console.WriteLine($"   So Ngay Cong : {topEmployee.SoNgayCong}");
                Console.WriteLine($"   Tong Gio Lam : {topEmployee.TongGioLam}");
            }
            // Ghi chu: Khong can 'else' vi da kiem tra danh sach rong o buoc 1.
            // topEmployee se khong bao gio la null neu buoc 1 da qua.
        }
    }
}