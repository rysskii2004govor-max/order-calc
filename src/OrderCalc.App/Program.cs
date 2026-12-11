using OrderCalc.App;

var p = new OrderProcessor { CustomerType = "gold" };
p.Add("Клавиатура", 3500m, 2);
p.Add("Мышь", 1200m, 1);
p.Process("RUB", "SALE5");
