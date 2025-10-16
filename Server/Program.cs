using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;

class ChatServer
{
    static List<TcpClient> clients = new List<TcpClient>();

    static void Main()
    {
        using (var db = new AppDbContext())
        {
            db.Database.EnsureCreated();
        }

        TcpListener listener = new TcpListener(IPAddress.Any, 5000);
        listener.Start();
        Console.WriteLine("Server basladi...");

        while (true)
        {
            TcpClient client = listener.AcceptTcpClient();
            lock (clients) { clients.Add(client); }
            Console.WriteLine("Yeni client qosuldu!");
            new Thread(() => HandleClient(client)).Start();
        }
    }

    static void HandleClient(TcpClient client)
    {
        NetworkStream stream = client.GetStream();
        byte[] buffer = new byte[1024];
        User loggedInUser = null;

        while (true)
        {
            try
            {
                int bytesRead = stream.Read(buffer, 0, buffer.Length);
                if (bytesRead == 0) break;

                string request = Encoding.UTF8.GetString(buffer, 0, bytesRead);
                string[] parts = request.Split('|');
                string command = parts[0];
                string response = "";

                using (var db = new AppDbContext())
                {
                    if (command == "SIGNUP")
                    {
                        string username = parts[1];
                        string password = parts[2];

                        if (db.Users.Any(u => u.Username == username))
                            response = "User artiq movcuddur";
                        else
                        {
                            db.Users.Add(new User { Username = username, Password = password });
                            db.SaveChanges();
                            response = "Qeydiyyat ugurla bitdi";
                        }
                    }
                    else if (command == "SIGNIN")
                    {
                        string username = parts[1];
                        string password = parts[2];

                        var user = db.Users.FirstOrDefault(u => u.Username == username && u.Password == password);
                        if (user != null)
                        {
                            loggedInUser = user;
                            response = "Daxil olma ugurludur";
                            Console.WriteLine($"[{username}] daxil oldu!");
                        }
                        else
                            response = "Istifadeci adi ve ya sifre yanlisdir";
                    }
                    else if (command == "MSG" && loggedInUser != null)
                    {
                        string msg = parts[1];
                        Console.WriteLine($"[{loggedInUser.Username}]: {msg}");


                        continue;
                    }
                    else
                        response = "Emr yanlisdir ve ya icaze verilmir";
                }

                if (!string.IsNullOrEmpty(response))
                {
                    byte[] responseData = Encoding.UTF8.GetBytes(response);
                    stream.Write(responseData, 0, responseData.Length);
                }
            }
            catch
            {
                Console.WriteLine("Client ayrildi.");
                break;
            }
        }

        lock (clients) { clients.Remove(client); }
        client.Close();
    }
}