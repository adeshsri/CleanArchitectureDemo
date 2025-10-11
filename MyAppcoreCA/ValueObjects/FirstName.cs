using MyAppcoreCA.Primitives;

namespace MyAppcoreCA.ValueObjects
{
    public class FirstName:ValueObject
    {
        public FirstName(string value)
        {
            Value=value;
            
        }
        public string Value { get; }

        public override IEnumerable<object> GetAtomicValues()
        {
            yield return Value;
        }
        

    }
}
