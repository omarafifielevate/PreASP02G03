using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PreASP02G03.Models;

namespace PreASP02G03.Controllers
{
    [Route("api/[controller]")]
    public class BooksController : ControllerBase
    {
        ////[Authorize(Roles = "Admin")]
        //public IActionResult GetCV()
        //{
        //    var path = Path.Combine(Directory.GetCurrentDirectory(), "cv", "DotNet_Omar_Afifi_Resume.docx.pdf");
        //    var bytes = System.IO.File.ReadAllBytes(path);
        //    return File(bytes, "Application/pdf");//, "OmarCv.pdf");
        //}


        //[Route("api/123")]
        public IActionResult GetAll(int id) //Get BaseUrl/api/Books/id
        {
            List<Book> books = new List<Book>()
            {
                new Book(1, "Programming"),
                new Book(2, "Advanced Programming"),
                new Book(3, "C#")
            };
            if (books == null)
                return NotFound();

            return Ok(books);

        }



    }
}
