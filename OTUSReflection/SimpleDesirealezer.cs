

using System.Reflection;

namespace OTUSReflection
{
    internal class SimpleDesirealezer
    {
        public F Get(string strSerialeze)
        {
            var typeAndFields = strSerialeze.Split('\n');
            var type = Type.GetType(typeAndFields[0]);
            var activator = Activator.CreateInstance(type) as F;
            foreach (var str in typeAndFields[1].Split(","))
            {
                var name = str.Split("=")[0];
                var value = str.Split("=")[1];

                var field = type.GetField(name)!;
                object resultValue = Convert.ChangeType(value, field.FieldType);
                field.SetValue(activator, resultValue);
            }

            return activator;
        }
    }
}
