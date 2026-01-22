Console.WriteLine("Hello, World!");

string myCoolVariable = "jsangkjdf";
string thisIsMySecondVariable = "SDJGNSDVNSDNVKSJLCCNEWNFOWIHJR(#@*%(@#%*@#*(%#@(*%#@%(*#J@(F(*#F*#WFJ*W)))))))";
Console.WriteLine($"Farpie Testing SuperTest {(myCoolVariable + thisIsMySecondVariable).Length}");

string moreOfThis = "    jsdkfs ljgnf sfkgvndfl  ";
Console.WriteLine($"[{moreOfThis}]");
Console.WriteLine(moreOfThis.ToUpper());

string evenMore = "Farpie farpie FARPIE FarPie FARPIE";

string doge = "Such " + evenMore + " Wow!";
Console.WriteLine(doge);

string doge2 = doge.Replace("Farpie", "Doge");
Console.WriteLine(doge2);

string doge3 = (evenMore.ToLower()).Replace("farpie", "doge");
Console.WriteLine($"{doge3} Wow !!!");

Console.WriteLine("Contains Doge " + doge3.Contains("doge"));

Console.WriteLine($"Meanwhile: |{moreOfThis.Trim()}|");

string songLyrics = "You say goodbye, and I say hello";
Console.WriteLine(songLyrics.Contains("goodbye"));
Console.WriteLine(songLyrics.Contains("greetings"));

Console.WriteLine(songLyrics.StartsWith("You"));
Console.WriteLine(songLyrics.EndsWith("hello"));
Console.WriteLine(songLyrics.StartsWith("goodbye"));