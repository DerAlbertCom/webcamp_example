using BadHomburgBlog.DomainModels;
using BadHomburgBlog.ViewModels;

namespace BadHomburgBlog.Controllers
{
    public static class MappingHelper
    {
        public static BlogModel ToModel(this Blog source)
        {
            var model = new BlogModel
            {
                Id = source.Id,
                Title = source.Title
            };
            foreach (var blogEntry in source.BlogEntries)
            {
                model.BlogEntries.Add(blogEntry.ToModel());
            }
            return model;
        }

        public static Blog ToEntity(this BlogModel source)
        {
            var entity = new Blog();
            source.CopyTo(entity);
            return entity;
        }

        public static void CopyTo(this BlogModel source, Blog destination)
        {
            destination.Id = source.Id;
            destination.Title = source.Title;
        }

        public static BlogEntryModel ToModel(this BlogEntry source)
        {
            var model = new BlogEntryModel
            {
                Id = source.Id,
                Title = source.Title,
                Text = source.Text,
                Date = source.Date,
                AuthorName = source.Author == null ? null : source.Author.Name
            };
            foreach (var comment in source.Comments)
            {
                model.Comments.Add(comment.ToModel());
            }
            return model;
        }

        public static BlogEntry ToEntity(this BlogEntryModel source)
        {
            var entity = new BlogEntry();
            source.CopyTo(entity);
            return entity;
        }

        public static void CopyTo(this BlogEntryModel source, BlogEntry destination)
        {
            destination.Id = source.Id;
            destination.Title = source.Title;
            destination.Text = source.Text;
            destination.Date = source.Date;
        }

        public static CommentModel ToModel(this Comment source)
        {
            return new CommentModel
            {
                Id = source.Id,
                Name = source.Name,
                Text = source.Text
            };
        }

        public static Comment ToEntity(this CommentModel source)
        {
            var entity = new Comment();
            source.CopyTo(entity);
            return entity;
        }

        public static void CopyTo(this CommentModel source, Comment destination)
        {
            destination.Id = source.Id;
            destination.Name = source.Name;
            destination.Text = source.Text;
        }
    }
}
