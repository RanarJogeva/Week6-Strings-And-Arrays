

string userName = "Ranar";

Console.WriteLine(userName.Length);
Console.WriteLine($"The last letter in you name is {userName[userName.Length - 1]}.");

string updateUserName = userName.Replace('a', '1').Replace('n', '2');

Console.WriteLine(updateUserName);

//int counter = 0;

//for (int i = 0; i < userName.Length; i++)
//{
//    if (userName[i] == 'a')
//    {  
//        counter++; //counter = counter + 1 
//    }
//}

//Console.WriteLine($"Your first name has {counter} r-letters.");