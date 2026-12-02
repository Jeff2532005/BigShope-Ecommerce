using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;
using project.AppData;
using project.Models;

namespace project.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDBContext _db;

        // Key lưu chuỗi json của Cart trong Session
        public const string CARTKEY = "cart";

        public ProductController(AppDBContext context)
        {
            this._db = context;
        }

        // --- CÁC HÀM HỖ TRỢ (Get/Clear/Save) ---
        List<CartItem> GetCartItems()
        {
            var session = HttpContext.Session;
            string jsoncart = session.GetString(CARTKEY);
            if (jsoncart != null)
            {
                return JsonConvert.DeserializeObject<List<CartItem>>(jsoncart);
            }
            return new List<CartItem>();
        }

        void ClearCart()
        {
            var session = HttpContext.Session;
            session.Remove(CARTKEY);
        }

        void SaveCartSession(List<CartItem> ls)
        {
            var session = HttpContext.Session;
            string jsoncart = JsonConvert.SerializeObject(ls);
            session.SetString(CARTKEY, jsoncart);
        }
        // ---------------------------------------

        public IActionResult Detail(int id)
        {
            Product pro = this._db.Products.Find(id);
            if (pro == null)
            {
                return NotFound();
            }
            return View(pro);
        }

        public IActionResult Index()
        {
            var products = _db.Products.ToList();
            return View(products);
        }

        /// <summary>
        /// Thêm sản phẩm vào cart
        /// </summary>
        [Route("addcart/{productid:int}", Name = "addcart")]
        public IActionResult AddToCart([FromRoute] int productid)
        {
            var product = _db.Products
                            .Where(p => p.Id == productid)
                            .FirstOrDefault();

            if (product == null)
                return NotFound("Không tìm thấy sản phẩm");

            // 1. Lấy giỏ hàng hiện tại
            var cart = GetCartItems();

            // 2. Kiểm tra xem sản phẩm đã có trong giỏ chưa
            var cartitem = cart.Find(p => p.product.Id == productid);

            if (cartitem != null)
            {
                // Nếu có rồi thì tăng số lượng
                cartitem.quantity++;
            }
            else
            {
                // Nếu chưa có thì thêm mới
                cart.Add(new CartItem() { quantity = 1, product = product });
            }

            // 3. QUAN TRỌNG: Lưu lại vào Session
            SaveCartSession(cart);

            // Chuyển hướng về trang giỏ hàng
            return RedirectToAction(nameof(Cart));
        }

        /// <summary>
        /// Xóa item trong cart
        /// </summary>
        [Route("/removecart/{productid:int}", Name = "removecart")]
        public IActionResult RemoveCart([FromRoute] int productid)
        {
            var cart = GetCartItems();

            // Tìm sản phẩm cần xóa
            var cartitem = cart.Find(p => p.product.Id == productid);

            if (cartitem != null)
            {
                // Xóa khỏi list
                cart.Remove(cartitem);
            }

            // Lưu lại Session
            SaveCartSession(cart);

            return RedirectToAction(nameof(Cart));
        }

        /// <summary>
        /// Cập nhật số lượng
        /// </summary>
        [Route("/updatecart", Name = "updatecart")]
        [HttpPost]
        public IActionResult UpdateCart([FromForm] int productid, [FromForm] int quantity)
        {
            // Cập nhật Cart thay đổi số lượng quantity ...
            var cart = GetCartItems();
            var cartitem = cart.Find(p => p.product.Id == productid);

            if (cartitem != null)
            {
                cartitem.quantity = quantity;
            }

            // Lưu lại Session
            SaveCartSession(cart);

            // Trả về OK để Ajax bên view xử lý reload trang
            return Ok();
        }

        [Route("/checkout")]
        public IActionResult CheckOut()
        {
            return View();
        }

        // --- THÊM ĐOẠN NÀY ĐỂ XỬ LÝ KHI BẤM NÚT "XÁC NHẬN" ---
        [Route("/checkout")]
        [HttpPost]
        public IActionResult CheckOut(string Hoten, string Sdt, string Diachi, string Ghichu)
        {
            // 1. Tại đây bạn có thể viết code lưu đơn hàng vào Database (nếu cần)
            // Ví dụ: var order = new Order { ... }; _db.Add(order); _db.SaveChanges();

            // 2. Quan trọng: Xóa sạch giỏ hàng sau khi đặt xong
            ClearCart();

            // 3. Chuyển hướng sang trang thông báo thành công
            return RedirectToAction("OrderSuccess");
        }

        // --- THÊM HÀM NÀY ĐỂ HIỆN TRANG CẢM ƠN ---
        [Route("/order-success")]
        public IActionResult OrderSuccess()
        {
            return View();
        }

        // Hiện thị giỏ hàng
        [Route("/cart", Name = "cart")]
        public IActionResult Cart()
        {
            return View(GetCartItems());
        }

        public IActionResult Prolist(int Id)
        {
            List<Product> proList = this._db.Products.Where(cat => cat.CategoryId == Id).ToList();
            return View(proList);
        }
    }
}