// Họ và tên: Phạm Tiến Phát
// Mã sinh viên: 23103100248
// Nội dung thực hiện: Module 5 - Attribute kiểm tra vai trò (Session) tại Controller.
using Nhom4_QLDeTaiNCKH.Filters;

namespace Nhom4_QLDeTaiNCKH.Helpers
{
    // Dùng chung kiểm tra tài khoản và vai trò với Module đăng nhập.
    public class PhanQuyenAttribute : AuthorizeRoleAttribute
    {
        public PhanQuyenAttribute(params string[] vaiTroChoPhep) : base(vaiTroChoPhep) { }
    }
}