using System.Linq.Expressions;
using Cereal_Api.Models;
using Cereal_Api.Models.DTO;

namespace Cereal_Api.Helpers
{
    public static class ProductHelper
    {
        public static IQueryable<Product> ApplyFilter(IQueryable<Product> query, Filter filter)
        {
            var parameter = Expression.Parameter(typeof(Product), "x");
            var property = Expression.PropertyOrField(parameter, filter.Field);

            // Convert value to property type
            var propertyType = Nullable.GetUnderlyingType(property.Type) ?? property.Type;
            var typedValue = Convert.ChangeType(filter.Value, propertyType);
            var constant = Expression.Constant(typedValue, property.Type);

            Expression comparison;

            switch (filter.Operator.ToLower())
            {
                case "=":
                case "eq":
                case "==":
                    comparison = Expression.Equal(property, constant);
                    break;
                case ">":
                    comparison = Expression.GreaterThan(property, constant);
                    break;
                case "<":
                    comparison = Expression.LessThan(property, constant);
                    break;
                case ">=":
                    comparison = Expression.GreaterThanOrEqual(property, constant);
                    break;
                case "<=":
                    comparison = Expression.LessThanOrEqual(property, constant);
                    break;
                case "contains":
                    var methodInfo = typeof(string).GetMethod("Contains", new[] { typeof(string) });
                    if (methodInfo == null)
                        throw new InvalidOperationException("Could not find 'string.Contains(string)' method.");

                    comparison = Expression.Call(property, methodInfo, constant);
                    break;
                default:
                    throw new NotSupportedException($"Operator {filter.Operator} not supported");
            }

            var lambda = Expression.Lambda<Func<Product, bool>>(comparison, parameter);
            return query.Where(lambda);
        }

        public static ProductDTO? MapProduct(this Product dto)
        {
            if (dto == null) return null;

            return new ProductDTO
            {
                Id = dto.Id.GetValueOrDefault(),
                Name = dto.Name ?? "",
                MFR = dto.MFR ?? "",
                Type = dto.Type ?? "",
                Calories = dto.Calories.GetValueOrDefault(),
                Protein = dto.Protein.GetValueOrDefault(),
                Fat = dto.Fat.GetValueOrDefault(),
                Sodium = dto.Sodium.GetValueOrDefault(),
                Fiber = dto.Fiber.GetValueOrDefault(),
                Carbo = dto.Carbo.GetValueOrDefault(),
                Sugars = dto.Sugars.GetValueOrDefault(),
                Potass = dto.Potass.GetValueOrDefault(),
                Vitamins = dto.Vitamins.GetValueOrDefault(),
                Shelf = dto.Shelf.GetValueOrDefault(),
                Weight = dto.Weight.GetValueOrDefault(),
                Cups = dto.Cups.GetValueOrDefault(),
                Rating = dto.Rating.GetValueOrDefault(),
            };
        }

        public static IEnumerable<ProductDTO> MapProductsFromList(IEnumerable<Product> data)
        {
            List<ProductDTO> result = new List<ProductDTO>();

            foreach (Product item in data)
            {
                var resultItem = MapProduct(item);
                if (resultItem != null) result.Add(resultItem);
            }

            return result;
        }

        public static Product? MapForCRUD(this ProductUpdate data)
        {
            if (data == null) return null;

            return new Product
            {
                Id = data.Id,
                Name = data.Name,
                MFR = data.MFR,
                Type = data.Type,
                Calories = data.Calories,
                Protein = data.Protein,
                Fat = data.Fat,
                Sodium = data.Sodium,
                Fiber = data.Fiber,
                Carbo = data.Carbo,
                Sugars = data.Sugars,
                Potass = data.Potass,
                Vitamins = data.Vitamins,
                Shelf = data.Shelf,
                Weight = data.Weight,
                Cups = data.Cups,
                Rating = data.Rating,
            };
        }

        // Maps a list of Product model from a list of ProductUpdate
        public static IEnumerable<Product?> MapForCRUDList(this IEnumerable<ProductUpdate> dtoList)
        {
            List<Product> result = new List<Product>();

            foreach (ProductUpdate item in dtoList)
            {
                var resultItem = MapForCRUD(item);
                if (resultItem != null) result.Add(resultItem);
            }

            return result;
        }
    }
}