using System;

namespace project.Models // Đảm bảo namespace trùng với dự án của bạn
{
    public class CartItem
    {
        public int quantity { set; get; }    // Số lượng sản phẩm
        public Product product { set; get; } // Thông tin sản phẩm
    }
}