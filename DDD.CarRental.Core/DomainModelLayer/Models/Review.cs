using DDD.SharedKernel.DomainModelLayer.Implementations;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DDD.CarRental.Core.DomainModelLayer.Models
{
    public class Review: Entity
    {
        public string Title { get; private set; }
        public string Text { get; private set; }
        public int Rating { get; private set; }
        public DateTime CreatedAt { get; private set; }
        public ReviewAuthor Author { get; private set; }

        protected Review() { }
        public Review(long reviewId, string title, string text, int rating, DateTime createdAt, ReviewAuthor author): base(reviewId)
        {
            if (title == null || title == "") throw new ArgumentException("Title cannot be empty");
            if (text == null || text == "") throw new ArgumentException("Text cannot be empty");
            if (rating < 1 || rating > 5) throw new ArgumentException("Rating must be between 1 and 5");

            Title = title;
            Text = text;
            Rating = rating;
            CreatedAt = createdAt;
            Author = author;
        }
    }
}
