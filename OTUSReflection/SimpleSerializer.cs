 

namespace OTUSReflection
{
    internal class SimpleSerializer
    {
        public string Get<T>( T inst)
        {
            var type = inst.GetType();
            var fields = type.GetFields();
            var valueStr = fields.Select(x => x.Name + "=" + x.GetValue(inst) );
            var result = string.Join(",",  valueStr);
            return type.FullName + "\n" + result;
        } 
    }
}
