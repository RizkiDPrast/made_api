using System;
using System.Threading.Tasks;
using Hangfire;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using made_api.Classes;
using made_api.Services;

namespace made_api.Controllers.Admin
{

    [Route("api/[controller]/[action]")]
    [Authorize(Roles = C.RoleAdmin)]
    [ApiController]
    public class TestController : ControllerBase
    {

        IEmailService _mailService;
        public TestController(IEmailService mailService)
        {
            _mailService = mailService;
        }
        public async Task<IActionResult> HangfireTest()
        {
            //background
            BackgroundJob.Enqueue(() => Console.WriteLine("Hangfire test background is running"));

            //background with delay
            BackgroundJob.Schedule(() => Console.WriteLine("Hangfire test background with delay is running"), TimeSpan.FromSeconds(5));

            //recurring
            // make sure app is always on
            RecurringJob.AddOrUpdate($"easyjob", () => Console.Write("Easy!"), Cron.Monthly);

            //sending mail with hangfire fire and forget
            //BackgroundJob.Enqueue<IEmailService>(x => x.Send("rizkidwip@gmail.com", "testmailname", "titletest", "<h2>Check mail with hanfire fire and forget</h2>", true, null));
            //Or
            await _mailService.SendQueue("rizkidwip@gmail.com", "testmailname", "titletest", "<h2>Check mail with hanfire fire and forget</h2>");

            await Task.Delay(0);
            return Ok("Done testing hangfire: Enqueue, Schedule, recurring & email\nCheck dashboard at /hangfire\ncheckemail");
            // return Ok("Done testing hangfire: Enqueue, Schedule, recurring & email\nCheck dashboard at /hangfire");
        }

        public async Task<IActionResult> TestMail()
        {
            await _mailService.Send("rizkidwip@gmail.com", "test from app", "TESTING MAILSERVICE", "ALL IS GOOD", false);
            return Ok("mail service ok");
        }
    }
}