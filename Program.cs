// See https://aka.ms/new-console-template for more information
//-----zmienne------
using System.Threading.Tasks.Dataflow;


var imie="";
char odp='q';
var wiek="";
int Wiek=0;
//------------------
Console.WriteLine("Zad 4\n\n");

Console.WriteLine("kobieta = k mezczyzna = m\n\n)");
odp=Console.ReadLine().ToLower()[0];
Console.WriteLine("Podaj swój wiek");
wiek=Console.ReadLine();
Wiek=int.Parse(wiek);
Console.WriteLine("Podaj swoje imie");
imie=Console.ReadLine();
imie=imie.ToLower();

if (odp == 'k'&& Wiek<30){
  Console.WriteLine("kobieta ponizej 30 lat");
}
else if (odp  == 'k' && Wiek == 30 && imie=="ewa"){
     Console.WriteLine("kobieta 30 lat o imieniu Ewa");
}
else if(odp != 'k' && Wiek<18){
    Console.WriteLine("mezczyzna ponizej 30 lat");
}
else {    Console.WriteLine("-------");
}