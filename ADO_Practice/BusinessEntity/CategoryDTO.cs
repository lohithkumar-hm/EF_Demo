using System;
using System.Collections.Generic;
using System.Text;

namespace EF_Practice.BusinessEntity
{
    public class CategoryDTO
    {
        public CategoryDTO()
        {
        }
        public CategoryDTO(int id, string name)
        {
            Id = id;
            Name = name;
        }

        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;




        public override bool Equals(object? obj)
        {
            ArgumentNullException.ThrowIfNull(obj);

            if (obj is CategoryDTO c)
            {
                return this.Id.Equals(c.Id);
            }
            else
                throw new ArgumentException($"{nameof(obj)} is not of type {nameof(CategoryDTO)}");
        }

        public override int GetHashCode()
        {
            const int seed = 78;
            return this.Id.GetHashCode() * seed;
        }

        public override string? ToString() =>
            $"Id:{Id}, Name:{Name}";
    }
}

