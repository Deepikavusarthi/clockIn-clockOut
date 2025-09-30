using System;
using System.Data;
using System.Data.SqlClient;
using System.Collections.Generic;



namespace ClockInClockOut
{
    class employeeclass
    {
        private static object connectionString;

        static void Main(string[] args)
        {
            Console.WriteLine("Welcome to the Clock In/Clock Out system!");
            Console.WriteLine("Please enter your employee ID:");
            string employeeId = Console.ReadLine();

            while (true)
            {
                Console.WriteLine("What would you like to do?");
                Console.WriteLine("1. Clock in");
                Console.WriteLine("2. Clock out");
                Console.WriteLine("3. Calculate Pay");
                Console.WriteLine("4. Exit");

                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        ClockIn(employeeId);
                        break;
                    case "2":
                        ClockOut(employeeId);
                        break;
                    case "3":
                        CalculatePayroll(employeeId);
                        break;
                    case "4":
                        Console.WriteLine("Thank you for using the Clock In/Clock Out system!");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Please try again.");
                        break;
                }
            }
        }

        static void ClockIn(string employeeId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand("INSERT INTO attendance (employee_id, clock_in_time) VALUES (@employeeId, @clockInTime)", connection);
                    command.Parameters.AddWithValue("@employeeId", employeeId);
                    command.Parameters.AddWithValue("@clockInTime", DateTime.Now);
                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected == 1)
                    {
                        Console.WriteLine("Clock in successful.");
                    }
                    else
                    {
                        Console.WriteLine("Clock in failed. Please try again.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Clock in failed. " + ex.Message);
                }
            }
        }

        static void ClockOut(string employeeId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand("UPDATE attendance SET clock_out_time = @clockOutTime WHERE employee_id = @employeeId AND CAST(clock_in_time AS DATE) = CAST(GETDATE() AS DATE) AND clock_out_time IS NULL", connection);
                    command.Parameters.AddWithValue("@employeeId", employeeId);
                    command.Parameters.AddWithValue("@clockOutTime", DateTime.Now);
                    int rowsAffected = command.ExecuteNonQuery();
                    if (rowsAffected == 1)
                    {
                        Console.WriteLine("Clock out successful.");
                    }
                    else
                    {
                        Console.WriteLine("Clock out failed. Either you have already clocked out today or your employee ID is incorrect.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Clock out failed. " + ex.Message);
                }
            }
        }
        static void CalculatePayroll(string employeeId)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    SqlCommand command = new SqlCommand("SELECT SUM(DATEDIFF(MINUTE, clock_in_time, clock_out_time)) FROM attendance WHERE employee_id = @employeeId AND CAST(clock_in_time AS DATE) = CAST(GETDATE() AS DATE)", connection);
                    command.Parameters.AddWithValue("@employeeId", employeeId);
                    object result = command.ExecuteScalar();

                    if (result != DBNull.Value && result != null)
                    {
                        int totalMinutes = Convert.ToInt32(result);
                        decimal payRate = 10.0; // Replace with the actual pay rate per hour
                        decimal totalPay = ((decimal)totalMinutes / 60) * payRate;

                        Console.WriteLine("Payroll Calculation:");
                        Console.WriteLine("Total Hours Worked: " + Math.Round((decimal)totalMinutes / 60, 2));
                        Console.WriteLine("Total Pay: $" + totalPay);
                    }
                    else
                    {
                        Console.WriteLine("No attendance records found for today or employee not found.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Payroll calculation failed. " + ex.Message);
                }
            }
        }

    }
}
