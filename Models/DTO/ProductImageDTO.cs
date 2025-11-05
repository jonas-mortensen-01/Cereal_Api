using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Cereal_Api.Models.DTO
{
    public class ProductImageDTO
    {
        public Guid? Id { get; set; }
        public Guid? ProductReference { get; set; }
        public string ImagePath { get; set; } = string.Empty;
    }
}