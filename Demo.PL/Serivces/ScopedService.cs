using System;

namespace Demo.PL.Serivces
{
    public class ScopedService:IScopedService
    {

        public Guid Guid { get; set; }
        public ScopedService()
        {
            Guid = Guid.NewGuid();
        }
        public string GetGuid()
        {
            return Guid.ToString();
        }
        public override string ToString()
        {
            return Guid.ToString();
        }
    }
}
