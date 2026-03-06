string contraseña;

do
{
	Console.Write("Ingrese la contraseña: ");
	contraseña = Console.ReadLine();

} while (contraseña != "1234");

Console.WriteLine("Contraseña correcta");