using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Nhom4_QLDeTaiNCKH.Migrations
{
    /// <inheritdoc />
    public partial class InitialSchema : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "BoMon",
                columns: table => new
                {
                    MaBoMon = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenBoMon = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    MoTa = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    EmailLienHe = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_BoMon", x => x.MaBoMon);
                });

            migrationBuilder.CreateTable(
                name: "TaiKhoan",
                columns: table => new
                {
                    MaTaiKhoan = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDangNhap = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    MatKhau = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    VaiTro = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TaiKhoan", x => x.MaTaiKhoan);
                });

            migrationBuilder.CreateTable(
                name: "DeTai",
                columns: table => new
                {
                    MaDeTai = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TenDeTai = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: false),
                    MaBoMon = table.Column<int>(type: "int", nullable: false),
                    SoNhomToiDa = table.Column<int>(type: "int", nullable: false),
                    LinhVucNghienCuu = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    DiemTrungBinhToiThieu = table.Column<double>(type: "float", nullable: false),
                    NgayBatDauDangKy = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HanDangKy = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MoTaDeTai = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    YeuCauSinhVien = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DeTai", x => x.MaDeTai);
                    table.ForeignKey(
                        name: "FK_DeTai_BoMon_MaBoMon",
                        column: x => x.MaBoMon,
                        principalTable: "BoMon",
                        principalColumn: "MaBoMon",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SinhVien",
                columns: table => new
                {
                    MaSinhVien = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaTaiKhoan = table.Column<int>(type: "int", nullable: true),
                    HoTen = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    NgaySinh = table.Column<DateTime>(type: "datetime2", nullable: true),
                    GioiTinh = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: true),
                    SoDienThoai = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DiaChi = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    LinhVucQuanTam = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    Nganh = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    DiemTrungBinh = table.Column<double>(type: "float", nullable: true),
                    KinhNghiemNghienCuu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SinhVien", x => x.MaSinhVien);
                    table.ForeignKey(
                        name: "FK_SinhVien_TaiKhoan_MaTaiKhoan",
                        column: x => x.MaTaiKhoan,
                        principalTable: "TaiKhoan",
                        principalColumn: "MaTaiKhoan",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "HoSoDangKyDeTai",
                columns: table => new
                {
                    MaHoSo = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Version = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    MaSinhVien = table.Column<int>(type: "int", nullable: false),
                    MaDeTai = table.Column<int>(type: "int", nullable: false),
                    NgayNop = table.Column<DateTime>(type: "datetime2", nullable: false),
                    DeCuongSoBo = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NgayXuLy = table.Column<DateTime>(type: "datetime2", nullable: true),
                    NhanXetXetDuyet = table.Column<string>(type: "nvarchar(max)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HoSoDangKyDeTai", x => x.MaHoSo);
                    table.ForeignKey(
                        name: "FK_HoSoDangKyDeTai_DeTai_MaDeTai",
                        column: x => x.MaDeTai,
                        principalTable: "DeTai",
                        principalColumn: "MaDeTai",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_HoSoDangKyDeTai_SinhVien_MaSinhVien",
                        column: x => x.MaSinhVien,
                        principalTable: "SinhVien",
                        principalColumn: "MaSinhVien",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "KetQuaGiaoDeTai",
                columns: table => new
                {
                    MaKetQuaGiaoDeTai = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHoSo = table.Column<int>(type: "int", nullable: false),
                    DiemDanhGia = table.Column<double>(type: "float", nullable: true),
                    NhanXet = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    KetQua = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    NgayCapNhat = table.Column<DateTime>(type: "datetime2", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_KetQuaGiaoDeTai", x => x.MaKetQuaGiaoDeTai);
                    table.ForeignKey(
                        name: "FK_KetQuaGiaoDeTai_HoSoDangKyDeTai_MaHoSo",
                        column: x => x.MaHoSo,
                        principalTable: "HoSoDangKyDeTai",
                        principalColumn: "MaHoSo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "LichBaoVeDeCuong",
                columns: table => new
                {
                    MaLichBaoVeDeCuong = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MaHoSo = table.Column<int>(type: "int", nullable: false),
                    ThoiGianBatDau = table.Column<DateTime>(type: "datetime2", nullable: false),
                    ThoiGianKetThuc = table.Column<DateTime>(type: "datetime2", nullable: false),
                    HinhThucBaoVe = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    DiaDiemHoacLienKet = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true),
                    GiangVienPhanBien = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    GhiChu = table.Column<string>(type: "nvarchar(max)", nullable: true),
                    TrangThai = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LichBaoVeDeCuong", x => x.MaLichBaoVeDeCuong);
                    table.ForeignKey(
                        name: "FK_LichBaoVeDeCuong_HoSoDangKyDeTai_MaHoSo",
                        column: x => x.MaHoSo,
                        principalTable: "HoSoDangKyDeTai",
                        principalColumn: "MaHoSo",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_BoMon_TenBoMon",
                table: "BoMon",
                column: "TenBoMon",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_DeTai_MaBoMon",
                table: "DeTai",
                column: "MaBoMon");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoDangKyDeTai_MaDeTai",
                table: "HoSoDangKyDeTai",
                column: "MaDeTai");

            migrationBuilder.CreateIndex(
                name: "IX_HoSoDangKyDeTai_MaSinhVien_MaDeTai",
                table: "HoSoDangKyDeTai",
                columns: new[] { "MaSinhVien", "MaDeTai" },
                unique: true,
                filter: "[TrangThai] IN (N'Chờ duyệt', N'Đạt xét duyệt', N'Chờ bảo vệ đề cương', N'Đã bảo vệ đề cương')");

            migrationBuilder.CreateIndex(
                name: "IX_KetQuaGiaoDeTai_MaHoSo",
                table: "KetQuaGiaoDeTai",
                column: "MaHoSo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_LichBaoVeDeCuong_MaHoSo",
                table: "LichBaoVeDeCuong",
                column: "MaHoSo",
                unique: true,
                filter: "[TrangThai] <> N'Đã hủy'");

            migrationBuilder.CreateIndex(
                name: "IX_LichBaoVeDeCuong_ThoiGianBatDau_ThoiGianKetThuc",
                table: "LichBaoVeDeCuong",
                columns: new[] { "ThoiGianBatDau", "ThoiGianKetThuc" });

            migrationBuilder.CreateIndex(
                name: "IX_SinhVien_MaTaiKhoan",
                table: "SinhVien",
                column: "MaTaiKhoan",
                unique: true,
                filter: "[MaTaiKhoan] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_TaiKhoan_TenDangNhap",
                table: "TaiKhoan",
                column: "TenDangNhap",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "KetQuaGiaoDeTai");

            migrationBuilder.DropTable(
                name: "LichBaoVeDeCuong");

            migrationBuilder.DropTable(
                name: "HoSoDangKyDeTai");

            migrationBuilder.DropTable(
                name: "DeTai");

            migrationBuilder.DropTable(
                name: "SinhVien");

            migrationBuilder.DropTable(
                name: "BoMon");

            migrationBuilder.DropTable(
                name: "TaiKhoan");
        }
    }
}
