using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Demo
{
    public class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public Gender Gender { get; set; }


        public void PersonDeepCopy(out Person person) 
        {
            
            person= new Person()
            {
                Id = this.Id,
                Name = this.Name,
                Gender = this.Gender
            };
            

        }
        public override string ToString()
        {
            return $"Id=>{Id}, Name=> {Name}, gender=>{Gender}";
        }
    }

    public enum Gender
    {
        male,   
        female
    }
}
