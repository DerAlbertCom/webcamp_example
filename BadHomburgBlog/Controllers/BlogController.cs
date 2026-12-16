using System;
using System.Linq;
using System.Web.Mvc;
using BadHomburgBlog.Data;
using BadHomburgBlog.DomainModels;
using BadHomburgBlog.ViewModels;

namespace BadHomburgBlog.Controllers
{
    [Authorize]
    public class BlogController : Controller
    {
        //
        // GET: /Blog/

        public ActionResult Index()
        {
            using (var dbContext = new BlogDbContext()){
                var model = dbContext.Blogs.AsEnumerable().Select(b => b.ToModel()).ToList();
                return View(model);
            }
        }

        public ActionResult Details(int id)
        {
            using (var dbContext = new BlogDbContext())
            {
                var model = dbContext.Blogs.Where(b=>b.Id==id).Single().ToModel();
                return View(model);
            }
        }

        public ActionResult Edit(int id)
        {
            using (var dbContext = new BlogDbContext())
            {
                var model = dbContext.Blogs.Where(b => b.Id == id).Single().ToModel();
                return View(model);
            }
        }

        [HttpPost]
        public ActionResult Edit(int id, BlogModel model)
        {
            if (ModelState.IsValid)
            {
                using (var dbContext = new BlogDbContext()){
                    var entity = dbContext.Blogs.Single(bm => bm.Id == id);
                    model.CopyTo(entity);
                    dbContext.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            return View(model);
        }

        public ActionResult Create()
        {
            return View(new BlogModel());
        }

        [HttpPost]
        public ActionResult Create(BlogModel model)
        {
            if (ModelState.IsValid){
                using (var dbContext= new BlogDbContext()){
                    var entity = model.ToEntity();
                    dbContext.Blogs.Add(entity);
                    dbContext.SaveChanges();
                    return RedirectToAction("Index");
                }
            }
            return View(model);
        }

    }
}