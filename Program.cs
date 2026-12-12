// See https://aka.ms/new-console-template for more information

namespace CuentaBancariaPOO
{
    public class Bank
    {
        public static List<Account> accounts = new List<Account>();

        public static void AddItems(Account ac)
        {
            accounts.Add(ac);
        }
    }

    internal class Program
    {
        public static void Main(string[] args)
        {
            Account actualAccount = null;
            decimal physicalMoney = 1500;

            Bank.AddItems(new Account("Walter White", 2008, 5000));
            Bank.AddItems(new Account("Mario Bros", 1983, 10000));
            Bank.AddItems(new Account("Lisa Simpson", 1989, 10000));

            Console.WriteLine("Bienvenido al Banco por favor introduzca su nombre de usuario");

            string accountName = Console.ReadLine();
            bool key = false;

            foreach (var item in Bank.accounts)
            {
                if (item.ownerName == accountName)
                {
                    key = Operators.AskCode("Bienvenido " + accountName + ", por favor introduzca su clave", item.keyAccount);
                    if (key)
                    {
                        actualAccount = item;
                        break;
                    }
                    else
                    {
                        Console.WriteLine("Clave incorrecta");
                        break;
                    }
                }
            }

            if (actualAccount == null)
            {
                Console.WriteLine("Usuario no encontrado");
                return;
            }


            char operation;

            do
            {

                Console.WriteLine($"Bienvenido {actualAccount.ownerName}");
                Console.WriteLine($"Saldo disponible: ${actualAccount.money}");
                Console.WriteLine($"Elija su operacion");

                Console.WriteLine($"-------------------------------------------");
                Console.WriteLine($"Deposito");
                Console.WriteLine($"Extraccion de dinero");
                Console.WriteLine($"Transferir");
                Console.WriteLine($"Salir");
                Console.WriteLine($"-------------------------------------------");
                operation = Operators.AskOption("A = Deposito, B = Extraccion, C = Transferir, D = Salir", "ABCD");

                switch (operation)
                {
                    case 'A':
                        actualAccount.DepositMoney(ref physicalMoney);
                        break;

                    case 'B':
                        decimal amount = Operators.AskAmount("Introduzca el monto para extraer dinero", actualAccount.money);
                        actualAccount.WithdrawMoney(amount, ref physicalMoney);
                        break;

                    case 'C':
                        Console.WriteLine("Elija el nombre de usuario al cual se le transferira dinero");
                        string other = Console.ReadLine();
                        actualAccount.TransferMoney(other);
                        break;

                    case 'D':
                        Console.WriteLine("Muchas gracias por su visita");
                        break;
                }
            }
            while (operation != 'D');




        }
    }

    public class Account
    {
        public string ownerName { get; private set; }
        public int keyAccount { get; private set; }
        public decimal money { get; private set; }

        public Account(string n, int nA, decimal m)
        {
            ownerName = n;
            keyAccount = nA;
            money = m;
        }

        public decimal AddMoney(decimal amount) => money += amount;

        public decimal RestMoney(decimal amount) => money -= amount;


        public void TransferMoney(string other)
        {
            if (money <= 0)
            {
                Console.WriteLine("No tienes saldo");
                return;
            }

            Account transferAccount = null;

            foreach (var item in Bank.accounts)
            {
                if (item.ownerName == ownerName) continue;

                if (item.ownerName.Trim().ToLower() == other.Trim().ToLower())
                {
                    transferAccount = item;
                    break;
                }
            }

            if (transferAccount == null)
            {
                Console.WriteLine("Usuario invalido");
                return;
            }

            decimal amount = Operators.AskAmount("Elija el monto para transferir", money);

            var secure = Operators.AskOption($"Va a enviarle {amount} a {other} ¿Es eso correcto? (Y/N)", "YN");

            if (secure == 'Y')
            {
                RestMoney(amount);
                transferAccount.AddMoney(amount);

                Console.WriteLine($"Le envio exitosamente {amount} a {other}");
                Console.WriteLine($"Saldo actual: ${money}");
            }
            else
            {
                Console.WriteLine("Cancelando operacion");

            }
        }

        public void DepositMoney(ref decimal physicalMoney)
        {
            if (physicalMoney <= 0)
            {
                Console.WriteLine("No hay dinero fisico");
                return;
            }

            decimal deployMoney = Operators.AskAmount($"Introduzca el monto a depositar", physicalMoney);

            physicalMoney -= deployMoney;
            AddMoney(deployMoney);

            Console.WriteLine($"Deposito exitoso");
            Console.WriteLine($"Saldo Actual: $ {money}");
        }

        public void WithdrawMoney(decimal am, ref decimal physicalMoney)
        {
            if (am <= 0)
            {
                Console.WriteLine("Sin saldo");
                return;
            }

            char confirmation = Operators.AskOption("Confirmar operacion? (Y/N)", "YN");

            if (confirmation == 'Y')
            {
                RestMoney(am);
                physicalMoney += am;
                Console.WriteLine("Operacion exitosa");
                Console.WriteLine($"Extrajo ${am}");
                Console.WriteLine($"Saldo actual ${money}");
            }
            else
            {
                Console.WriteLine("Cancelando operacion");
            }
        }


    }
    public static class Operators
    {
        public static char AskOption(string message, string allowed)
        {
            while (true)
            {
                Console.WriteLine(message);
                string input = (Console.ReadLine() ?? "").Trim().ToUpper();

                if (input.Length == 1 && allowed.Contains(input[0]))
                {
                    return input[0];
                }
                Console.WriteLine("Opcion invalida, Ingrese una de estas opciones: " + allowed);
            }

        }

        public static decimal AskAmount(string amount, decimal allowed)
        {
            if (allowed <= 0) return allowed;

            while (true)
            {

                Console.WriteLine(amount);
                string input = Console.ReadLine() ?? "";

                if (decimal.TryParse(input, out decimal number) && number <= allowed && number > 0 && !input.Contains("."))
                {
                    return number;
                }
                Console.WriteLine("Opcion invalida. Ingrese otro monto usando comas sin puntos");
            }
        }

        public static bool AskCode(string message, int correctCode)
        {
            int attempts = 3;

            while (attempts > 0)
            {
                Console.WriteLine($"{message}, tiene {attempts} intentos");
                string input = Console.ReadLine() ?? "";

                if (int.TryParse(input, out int number) && number == correctCode)
                {
                    return true;
                }
                attempts--;
                Console.WriteLine("Clave invalida");
            }

            return false;
        }
    }
}