Console.WriteLine("Task5: Datetime");
// Create a DateTime variable representing your birthdate
DateTime birthDate = new DateTime(2003, 12, 26);

// Create another DateTime variable representing the current date and time
DateTime currentDate = DateTime.Now;

// Calculate your age using TimeSpan
TimeSpan ageSpan = currentDate - birthDate;
int ageInYears = (int)(ageSpan.TotalDays / 365.25); // Approximate year calculation

// Print birthdate, current date, and age
Console.WriteLine($"Your Birthdate: {birthDate.ToShortDateString()}");
Console.WriteLine($"Current Date: {currentDate.ToShortDateString()}");
Console.WriteLine($"Your Age: {ageInYears} years");

// Add 10 days to your birthdate
DateTime newDate = birthDate.AddDays(10);
Console.WriteLine($"10 days after your birthdate: {newDate.ToShortDateString()}");