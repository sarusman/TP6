namespace SharedModels.Records;

public record EmpruntRecord
(
    int Id,
    DateTime BorrowDate,
    DateTime? ReturnDate,
    string UserName,
    string BookTitle
);
