using System.ComponentModel.DataAnnotations;



namespace NativeSpecial.Utility
{
    public class NoGmailAttribute: ValidationAttribute
    {
        public override bool IsValid(object? value)
        {
           if(value!= null)
            {
                if(value.ToString().ToLower().EndsWith("gmail"))
                {
                    return true;
                }
                else
                {
                    return false;
                }
            }
            return base.IsValid(value); 
        }
    }
}
