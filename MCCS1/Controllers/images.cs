//using CloudinaryDotNet.Actions;
//using CloudinaryDotNet;
//using Microsoft.AspNetCore.Mvc;

//namespace mccs1.Controllers
//{
//    public class ImagesController : Controller
//    {
//        private readonly Cloudinary _cloudinary;

//        public ImagesController(Cloudinary cloudinary)
//        {
//            _cloudinary = cloudinary;
//        }




































































































































//        [HttpPost]
//        public async Task<IActionResult> Upload(IFormFile file)
//        {
//            if (file != null && file.Length > 0)
//            {
//                // إعداد خصائص رفع الصورة
//                var uploadParams = new ImageUploadParams()
//                {
//                    File = new FileDescription(file.FileName, file.OpenReadStream())
//                };

//                // رفع الصورة إلى Cloudinary
//                var uploadResult = await _cloudinary.UploadAsync(uploadParams);

//                // الحصول على الرابط الخاص بالصورة
//                string imageUrl = uploadResult.SecureUrl.ToString();

//                // قم بتخزين الرابط في قاعدة البيانات حسب منطق تطبيقك، مثلاً في الـ model:
//                // MyViewModel.Images = imageUrl

//                // يمكنك إعادة التوجيه أو عرض صفحة تؤكد نجاح العملية
//                return RedirectToAction("Index");
//            }
//            return View();
//        }
//    }
//}
