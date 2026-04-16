using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment_04
{
    public class GenericRepository<T> : IRepository<T> where T : Entity
    {
        private List<T> items = new List<T>();

        public void Add(T item)
        {
            items.Add(item);
        }

        public void Remove(T item)
        {
            items.Remove(item);
        }

        public void Save()
        {
            Console.WriteLine("Data saved successfully.");
        }

        public IEnumerable<T> GetAll()
        {
            return items;
        }

        public T GetById(int id)
        {
            T item = items.FirstOrDefault(x => x.Id == id);

            if (item == null)
            {
                throw new Exception("Item not found.");
            }

            return item;
        }
    }
}