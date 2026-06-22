namespace GatherUp.Core.Exceptions;

public class NotFoundException : Exception
{
    public NotFoundException(string entityName, int id)
        : base($"{entityName} עם מזהה {id} לא נמצא.") { }
}

public class LockedReceiptException : Exception
{
    public LockedReceiptException(string receiptNumber)
        : base($"קבלה {receiptNumber} נעולה ולא ניתן לערוך או למחוק אותה.") { }
}

public class InvalidInputException : Exception
{
    public InvalidInputException(string message) : base(message) { }
}

public class DuplicateEntityException : Exception
{
    public DuplicateEntityException(string entityName, string identifier)
        : base($"{entityName} עם הערך '{identifier}' כבר קיים במערכת.") { }
}
