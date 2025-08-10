using eCommerce.SharedLibrary.DTOs;
using ProductApi.Domain.Entities;

namespace ProductApi.Application.DTOs.Conversions
{
    public static class CategoryConversion
    {
        public static (CategoryDTO?, IEnumerable<CategoryDTO>?) FromEntity(Category? entity, IEnumerable<Category>? entities)
        {
            if (entity != null)
            {
                return (new CategoryDTO(entity.Id, entity.Name, entity.Description), null);
            }

            if (entities != null && entities.Any())
            {
                var list = entities.Select(x => new CategoryDTO(x.Id, x.Name, x.Description)).ToList();
                return (null, list);
            }

            return (null, null);
        }

        public static Category ToEntity(CategoryDTO dto)
        {
            return new Category
            {
                Id = dto.Id,
                Name = dto.Name,
                Description = dto.Description
            };
        }
    }
}