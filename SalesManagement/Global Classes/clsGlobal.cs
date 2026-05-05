using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using SalesManagement.Busniess;
using Microsoft.Win32;


namespace SalesManagement.GlobalClasses
{
    internal static  class clsGlobal
    {
        public static clsUser CurrentUser = null!;

        public static bool RememberUsernameAndPasswordToFile(string Username, string Password)
        {

            try
            {
                //this will get the current project directory folder.
                string currentDirectory = System.IO.Directory.GetCurrentDirectory();


                // Define the path to the text file where you want to save the data
                string filePath = currentDirectory + "\\data.txt";

                //incase the username is empty, delete the file
                if (Username == "" && File.Exists(filePath))
                {
                    File.Delete(filePath);
                    return true;
                }

                // concatonate username and passwrod withe seperator.
                string dataToSave = Username + "#//#" + Password;

                // Create a StreamWriter to write to the file
                using (StreamWriter writer = new StreamWriter(filePath))
                {
                    // Write the data to the file
                    writer.WriteLine(dataToSave);

                    return true;
                }

            }
            catch (Exception ex)
            {
                clsGlobal.LoggingErrorEvent($"An error occurred: {ex.Message}");
                return false;
            }

        }

        public static bool RememberUsernameAndPasswordToRegistry(string Username, string Password)
        {
            // Specify the Registry key and path
            // string keyPath = @"HKEY_LOCAL_MACHINE\SOFTWARE\SalesManagement";
            string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\SalesManagement";

            if (Username == "")
            {
                try
                {
                    Registry.SetValue(keyPath, "Username", "", RegistryValueKind.String);
                    Registry.SetValue(keyPath, "Password", "", RegistryValueKind.String);

                    Console.WriteLine($"Value Username and Password successfully written to the Registry.");
                }
                catch (Exception ex)
                {
                    clsGlobal.LoggingErrorEvent($"An error occurred: {ex.Message}");
                    return false;
                }
                return false;
            }

            try
            {
                Registry.SetValue(keyPath, "Username", Username, RegistryValueKind.String);
                Registry.SetValue(keyPath, "Password", Password, RegistryValueKind.String);

                Console.WriteLine($"Value Username and Password successfully written to the Registry.");
            }
            catch (Exception ex)
            {
                clsGlobal.LoggingErrorEvent($"An error occurred: {ex.Message}");
                return false;
            }

            return true;
        }

        //public static bool GetStoredCredentialFromFile(ref string Username, ref string Password)
        //{
        //    //this will get the stored username and password and will return true if found and false if not found.
        //    try
        //    {
        //        //gets the current project's directory
        //        string currentDirectory = System.IO.Directory.GetCurrentDirectory();

        //        // Path for the file that contains the credential.
        //        string filePath = currentDirectory + "\\data.txt";

        //        // Check if the file exists before attempting to read it
        //        if (File.Exists(filePath))
        //        {
        //            // Create a StreamReader to read from the file
        //            using (StreamReader reader = new StreamReader(filePath))
        //            {
        //                // Read data line by line until the end of the file
        //                string line;
        //                while ((line = reader.ReadLine()) != null)
        //                {
        //                    Console.WriteLine(line); // Output each line of data to the console
        //                    string[] result = line.Split(new string[] { "#//#" }, StringSplitOptions.None);

        //                    Username = result[0];
        //                    Password = result[1];
        //                }
        //                return true;
        //            }
        //        }
        //        else
        //        {
        //            return false;
        //        }
        //    }
        //    catch (Exception ex)
        //    {
        //        clsGlobal.LoggingErrorEvent($"An error occurred: {ex.Message}");
        //        return false;
        //    }

        //}

        //public static bool GetStoredCredentialFromRegistry(ref string Username, ref string Password)
        //{

        //    // Specify the Registry key and path
        //    // string keyPath = @"HKEY_LOCAL_MACHINE\SOFTWARE\SalesManagement";
        //    string keyPath = @"HKEY_CURRENT_USER\SOFTWARE\SalesManagement";
            
        //    try
        //    {
                

        //        // Read the value from the Registry
        //        Username = Registry.GetValue(keyPath, "Username", "") as string;
        //        Password = Registry.GetValue(keyPath, "Password", "") as string;


        //        if(Username == "")
        //            return false;
                
        //    }
        //    catch (Exception ex)
        //    {
        //        clsGlobal.LoggingErrorEvent($"An error occurred: {ex.Message}");
        //        return false;
        //    }

        //    return true;

        //}


        public static void LoggingInformationEvent(string InformationMessage)
        {
            // Specify the source name for the event log
            string sourceName = "SalesManagement";


            // Create the event source if it does not exist
            if (!EventLog.SourceExists(sourceName))
            {
                EventLog.CreateEventSource(sourceName, "Application");
                Console.WriteLine("Event source created.");
            }


            // Log an information event
            EventLog.WriteEntry(sourceName, InformationMessage, EventLogEntryType.Information);

        }

        public static void LoggingWarningEvent(string WarningMessage)
        {
            // Specify the source name for the event log
            string sourceName = "SalesManagement";


            // Create the event source if it does not exist
            if (!EventLog.SourceExists(sourceName))
            {
                EventLog.CreateEventSource(sourceName, "Application");
                Console.WriteLine("Event source created.");
            }

            // Log a Warning event
            EventLog.WriteEntry(sourceName, WarningMessage, EventLogEntryType.Warning);

        }

        public static void LoggingErrorEvent(string ErrorMessage)
        {
            // Specify the source name for the event log
            string sourceName = "SalesManagement";


            // Create the event source if it does not exist
            if (!EventLog.SourceExists(sourceName))
            {
                EventLog.CreateEventSource(sourceName, "Application");
                Console.WriteLine("Event source created.");
            }

            // Log an Error event
            EventLog.WriteEntry(sourceName, ErrorMessage, EventLogEntryType.Error);

        }

    }
}
