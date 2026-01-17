
using Newtonsoft.Json;
using OTUSReflection;
using System.Diagnostics;

var simpleSerialezer = new SimpleSerializer();
var simpleDeserialezer = new SimpleDesirealezer();
var result = new List<string>();
var watch = new Stopwatch();
watch.Start();
for (int i = 0; i < 10_000; i++)
{
     result.Add(simpleSerialezer.Get(F.GetInst()));    
}
watch.Stop();
Console.WriteLine("Время выполнения сериализации: {0} мс", watch.ElapsedMilliseconds);

watch.Start();
foreach (var item in result)
{
    simpleDeserialezer.Get(item);
}
watch.Stop();
Console.WriteLine("Время выполнения десериализации: {0} мс", watch.ElapsedMilliseconds);


watch.Start();
var resultJson = new List<string>(); ;
for (int i = 0; i < 10_000; i++)
{
    resultJson.Add(JsonConvert.SerializeObject(F.GetInst()));
   
}
watch.Stop();
Console.WriteLine("Время выполнения: {0} мс", watch.ElapsedMilliseconds);

watch.Start(); 
for (int i = 0; i < 10_000; i++)
{
    JsonConvert.DeserializeObject(resultJson[i]);

}
watch.Stop();
Console.WriteLine("Время выполнения: {0} мс", watch.ElapsedMilliseconds);
