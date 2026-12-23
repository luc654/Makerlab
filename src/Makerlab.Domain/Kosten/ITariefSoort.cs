namespace Makerlab.Domain.Kosten;

/// <summary>
/// "Het lab wil later ook andere tariefvormen kunnen invoeren (bijv. een daltarief)."
/// we make this shit usign interface because we love complex stuff and because we can add generic rules later 
/// </summary>
///

// ████████████████████████████████████████████████████████████████████████████████████████████████████████
// ████████████████████████████████████████████████████████████████████████████████████████████████████████
// ████████████████████████████████████████████████████████████████████████████████████████████████████████
// ████████████████████████████████████████████████████████████████████████████████████████████████████████
// ████████████████████████████████████████████████████████████████████████████████████████████████████████
// ████████████████████████████████████████████████████████████████████████████████████████████████████████
//                                                                                                         
//                                                                                                         
//                                                     ██                                                  
//                                                   ██████                                                
//                                                   ██  ██                                                
//                                         ▒▒▒▒▒▒▒▒████▒▒████▒▒▒▒▒▒▒▒                                      
//                                         ██████████████████████████                                      
//                                           ██  ██▓▓      ▓▓██  ██                                        
//                                           ██▓▓██          ██████                                        
//                                             ██              ██                                          
//                                           ████              ██                                          
//                                           ██  ██          ██  ██                                        
//                                           ██  ████      ████  ██                                        
//                                         ██████████████████████████                                      
//                                                   ██  ██                                                
//                                                   ██████                                                
//                                                     ██                                                  
//                                                     ██                                                  
//                                                                                                         
// ████████████████████████████████████████████████████████████████████████████████████████████████████████
// ████████████████████████████████████████████████████████████████████████████████████████████████████████
// ████████████████████████████████████████████████████████████████████████████████████████████████████████
// ████████████████████████████████████████████████████████████████████████████████████████████████████████
// ████████████████████████████████████████████████████████████████████████████████████████████████████████
// ████████████████████████████████████████████████████████████████████████████████████████████████████████


public abstract class ITariefSoort
{
    public abstract decimal BerekenBedrag(decimal bedrag);

    protected static class RolTarief
    {
        // Add these M otehrwise the calculation will freak out because this language is made by bill gates and bill gates is 
        public const decimal Student    = 1.00m;
        public const decimal Medewerker = 0.50m;
        public const decimal Extern     = 1.50m;
    }
}


public class StudentTarief : ITariefSoort
{
    public override decimal BerekenBedrag(decimal bedrag)
    {
        return bedrag * RolTarief.Student;
    }
}

public class MedewerkerTarief : ITariefSoort
{
    public override decimal BerekenBedrag(decimal bedrag)
    {
        return bedrag * RolTarief.Medewerker;
    }
}

public class ExternTarief : ITariefSoort
{
    public override decimal BerekenBedrag(decimal bedrag)
    {
        return bedrag * RolTarief.Extern;
    }
}