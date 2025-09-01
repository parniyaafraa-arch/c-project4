namespace c__project4
{
    enum Gender
    {
        Male,
        Female

    }
    internal class Program
    {
        static void Main(string[] args)
        {
            string Firstname;
            Console.WriteLine("enter your first name");
            Firstname = Console.ReadLine();

            string Lastname;
			Console.WriteLine("enter your last name");
			Lastname = Console.ReadLine();
            string Phonenume = phoneNumber();
			static string phoneNumber()

			{
                string Phonenum;
                Console.WriteLine("please enter your phone nember:");
                Phonenum = Console.ReadLine();
                while (Phonenum.All(char.IsDigit))
                {
                    if (Phonenum.Length == 11 && Phonenum.StartsWith("09")) ;
                    else if (Phonenum.Length==13&&Phonenum.StartsWith("+98"))
                    {
                        Phonenum = Phonenum.Replace("+98", "0");
                    }
                    else
                    {
						Console.WriteLine("please enter your valid phone nember!");
                        phoneNumber();
					}
                    return Phonenum;
                }
                return null;
			}
			int Ncode;
			Console.WriteLine("please enter your national code");
            Ncode =int.Parse(Console.ReadLine());
            Gender gender = GetGenderFormUser();
            static Gender GetGenderFormUser()
            {
                while (true)
                {
                    string GenderIn;
					Console.WriteLine("please enter your gender:M->male,F->female");
                    GenderIn = Console.ReadLine();
                    if (GenderIn == "m")
                        return Gender.Male;
                    else if
                        (GenderIn == "F")
                        return Gender.Female;
                    else
						Console.WriteLine("please enter your valid gender!");
				}
            
            }
            string birth;
			Console.WriteLine("please enter your of birth");
            birth = Console.ReadLine();
            DateTime birthDate = DateTime.Parse(birth);
            int age = Calculateage(birthDate);
            static int Calculateage(DateTime birthDate)
            {
                DateTime today = DateTime.Today;
                int age = today.Year - birthDate.Year;
                return age;
            }
            string city;
			Console.WriteLine("please enter your city");
            city = Console.ReadLine();

			Console.WriteLine("First name:"+Firstname);
			Console.WriteLine("Last name:" +Lastname);
			Console.WriteLine("Phone Number:" + Phonenume);
			Console.WriteLine("National code:" +Ncode);
			Console.WriteLine("Age:" + age);
			Console.WriteLine("your uniqe code:"+Guid.NewGuid().ToString());




		}








    }
}
