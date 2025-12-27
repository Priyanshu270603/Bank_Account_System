using Bank_Account_System;

Account account = new Account(50000);

Console.WriteLine("What work you have?");

string? ans = Console.ReadLine();

try
{
    switch (ans)
    {
        case "Deposit":

            Console.Write("Enter the amount you want to deposit: ");
            decimal depositAmount = Convert.ToDecimal(Console.ReadLine());
            decimal? balanceAfterDeposit = account.Deposit(depositAmount);
            Console.Write("Your balance is: {0}", balanceAfterDeposit);
            break;

        case "Withdraw":

            Console.Write("Enter the amount you want to withdraw: ");
            decimal withdrawAmount = Convert.ToDecimal(Console.ReadLine());
            decimal? balanceAfterWithdraw = account.Withdraw(withdrawAmount);
            Console.Write("Your balance is: {0}", balanceAfterWithdraw);
            break;


        default:

            Console.WriteLine("Link fail hai baad me aaiye!!!!");
            break;
    }
}

catch (Exception ex)
{
    Console.WriteLine(ex.Message);
}