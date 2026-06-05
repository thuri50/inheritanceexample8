Nzuricommitee chairman1 = new chairman();
chairman1.name = "wafula";
chairman1.position = "chairman";
chairman1.age = 45;
chairman1.department = "healthawareness";
chairman1.email = "stephenthuri567@gmail.com";
Console.WriteLine($"the {chairman1.department} {chairman1.position} mr {chairman1.name} who was turning {chairman1.age} years old in the organization");
Console.WriteLine($"the chairman looked into his email which is {chairman1.email} and found a notice notifying about the meeting which was to be held today");
chairman1.AttendedMeeting();
Console.WriteLine("----------------------------------------------------------------------");
chairman v1 = new chairman();
v1.ConductMeeting();
v1.AttendedMeeting();
secretary s1 = new secretary();
s1.name = "DR.Kagwe"; s1.position = "secretary";
s1.age = 30;
s1.TakeMinutes();
s1.AttendedMeeting();
Console.WriteLine($"{s1.name} since been the {s1.position} of the commitee {s1.TakeMinutes} when he was {s1.age} years old");
treasurer t1 = new treasurer();
t1.ManageFunds();
t1.AttendedMeeting();
member m1 = new member();
m1.ParticipateInDiscussion();
membersabsent ma1 = new membersabsent();
ma1.numberofmembersabsent = 25;
ma1.AbsentFromMeeting();
ma1.reasonforabsence();
Console.WriteLine($"{ma1.numberofmembersabsent} members {ma1.AbsentFromMeeting} because {ma1.reasonforabsence} ");








//parent class
class Nzuricommitee
{
    //data members
    public string name;
    public string position;
    public int age;
    public string department;
    public string email;
    public void AttendedMeeting()
    {
        Console.WriteLine("Attended the meeting");
    }
}
//child class



 