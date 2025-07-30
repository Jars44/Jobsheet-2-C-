// See https://aka.ms/new-console-template for more information

String input;
do
{
    Console.WriteLine("Masukkan sebuah angka (atau ketik 'stop'): ");
    input = Console.ReadLine();
    if (input != "stop")
    {
        int angka = int.Parse(input);
        if (angka % 2 == 0)
        {
            Console.WriteLine("Angkamu adalah genap, silahkan coba lagi");
        }
        else
        {
            Console.WriteLine("Angkamu adalah ganjil, silahkan coba lagi");
        }
    }
} while (input != "stop");

//Console.Write("Masukkan sebuah angka: ");
//int angka = int.Parse(Console.ReadLine());

//if (angka % 2 == 0)
//{
//    Console.WriteLine("Angkamu adalah Genap");
//}
//else
//{
//    Console.WriteLine("Angkamu adalah Ganjil");
//}