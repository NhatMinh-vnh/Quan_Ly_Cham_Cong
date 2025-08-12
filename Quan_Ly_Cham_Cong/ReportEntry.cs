// File: ReportEntry.cs
namespace QuanLyChamCong
{
    // Day la "khuon mau" cho mot dong trong file bao cao.
    // Cac ten thuoc tinh (MaNhanVien, SoNgayCong, TongGioLam)
    // PHAI TRUNG KHOP voi ten trong file JSON de Deserialization hoat dong.
    public class ReportEntry
    {
        public string MaNhanVien { get; set; }
        public int SoNgayCong { get; set; }
        public double TongGioLam { get; set; }
    }
}
