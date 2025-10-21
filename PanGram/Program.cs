namespace PanGram;

class Program
{
    static void Main(string[] args)
    {
        string string2Check = "The quick brown fox jumps over the lazy dog";
        
        // this method will check if the string below contains 
        // every letter of the alphabet.
        Console.WriteLine($"\n{string2Check}");
        if (IsPanGram(string2Check) == true)
            Console.WriteLine("Yes, the above string above is a PanGram");
        else
        {
            Console.WriteLine("No, the above string above is a PanGram");
        }
    }

    public static bool IsPanGram( string myString )
    {
        int[] charCount = new int[ 26 ];
        int index;
        foreach ( char c in myString ) {
            
            char lowerCaseChar = Char.ToLower( c );
            
            if ( lowerCaseChar >= 'a' && lowerCaseChar <= 'z' ) {
              
                index = lowerCaseChar - 'a';
                
                charCount[index]++;
                // Console.WriteLine($"char = {lowerCaseChar} index = {index} charCount[index]");
            }
        }
        
        for ( int i = 0; i < 26; i++ ) {
            
            if ( charCount[i] == 0 ) {
                return false;
            }
        }
        // Yes, it's a pangram
        return true;
    }
}