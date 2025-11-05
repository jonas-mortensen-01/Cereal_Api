using System.Linq.Expressions;
using Cereal_Api.Models;
using Cereal_Api.Models.DTO;

namespace Cereal_Api.Helpers
{
    public static class ImageHelper
    {
        public static ProductImageDTO? MapImage(this ProductImage data)
        {
            if (data == null) return null;

            return new ProductImageDTO
            {
                Id = data.Id.GetValueOrDefault(),
                ProductReference = data.ProductReference.GetValueOrDefault(),
                ImagePath = data.ImagePath ?? ""
            };
        }
    }
}