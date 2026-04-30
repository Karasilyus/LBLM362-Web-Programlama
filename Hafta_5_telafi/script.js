document.getElementById("x").innerHTML = "Mustafa Efe Aydın";
console.log("Bu bir log mesajıdır.");
let x = 5;
let name = "Mustafa Efe";
let z = 3.1,
  surname = "Aydın";
var a = 9;
const pi = 3.14;
const person1 = { firstName: "Efe", lastName: "Aydın", age: 22 };

typeof x;
typeof Aydın;
typeof 9;

const person2 = {
  firstName: "John",
  lastName: "Doe",
  age: 50,
  fullName: function () {
    return this.firstName + " " + this.lastName;
  },
};

const cars = ["Saab", "Volvo", "BMW"];





function hesapla() {
    // 1. Kullanıcının girdiği değerleri HTML'den çek ve sayıya dönüştür
    let sayi1 = parseFloat(document.getElementById("sayi1").value);
    let sayi2 = parseFloat(document.getElementById("sayi2").value);
    let islem = document.getElementById("islem").value;
    
    let sonuc; // Sonucu tutacağımız değişken

    // 2. Seçilen işleme göre matematiği yap
    if (islem === "toplama") {
        sonuc = sayi1 + sayi2;
    } else if (islem === "cikarma") {
        sonuc = sayi1 - sayi2;
    } else if (islem === "carpma") {  
        sonuc = sayi1 * sayi2;
    } else if (islem === "bolme") {
        // Sıfıra bölünme hatasını önlemek için ufak bir kontrol ekleyebiliriz
        if (sayi2 === 0) {
            alert("Bir sayı 0'a bölünemez!");
            return; // Fonksiyonu burada durdur
        }
        sonuc = sayi1 / sayi2;
    }

    // 3. Bulunan sonucu alert ile ekrana yazdır
    window.alert("İşlemin Sonucu: " + sonuc);
}