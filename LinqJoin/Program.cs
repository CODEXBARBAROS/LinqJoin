using LinqJoin;

var yazarlar = new List<Author>
{
    new Author{AuthorId = 1 , Name = "Orhan"},
    new Author{AuthorId = 2, Name = "Elif"},
    new Author{AuthorId = 3 , Name = "Ayşe"},
    
};

var kitaplar = new List<Book>
{
    new Book{BookId = 1, Title = "Kar" , AuthorId = 1},
    new Book{BookId = 2 , Title = "İstanbul" , AuthorId = 1},
    new Book{BookId = 3 , Title = "Beyoğlu Rapsodisi" , AuthorId = 2}
};

var sonuc = from kitap in kitaplar
            join yazar in yazarlar
            on kitap.AuthorId equals yazar.AuthorId
            select new
            {
                KitapBasligi = kitap.Title,
                YazarAdi = yazar.Name
            };

foreach (var item in sonuc)
{
    Console.WriteLine($"Kitap: {item.KitapBasligi} , Yazar: {item.YazarAdi}");
}