using Demo.DAL.Models;
using Microsoft.AspNetCore.Mvc;
using System.Net;
using System.Net.Mail;

namespace Demo.PL.Helper
{
	public class EmailSettings
	{
		public static void SendEmail(Email email) {

			//To Send Email => We need email server
			//Email Prvider=> ex:Gmail
			//SmtpClient=>Simple Mail Transfer Protocol=> Not used today
			//var client = SmtpClient("Host","port");
			
			var client =new  SmtpClient("smtp.gmail.com",587);
			client.EnableSsl = true;
			//sender Credentials


			//"ischoolh26@gmail.com", "htjk tjog vaux ihpp"
			client.Credentials = new NetworkCredential("ischoolh26@gmail.com", "htjk tjog vaux ihpp");
			client.Send("ischoolh26@gmail.com", email.Recipients,email.Subject,email.Body);


		}
		
    }
}
