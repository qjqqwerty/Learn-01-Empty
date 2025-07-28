class Animal():
    def __init__(self, name, age, favorite_food):
        self.name = name
        self.age = age
        self.favorite_food = favorite_food
        pass

    def describe_eating_habits(self):
        print(f"我叫{self.name}")


class HumanClass(Animal):
    def __init__(self, name, age, favorite_food, hight):
        super().__init__(name, age, favorite_food)
        self.hight = hight
        pass
    
    def describe_eating_habits(self):
        super().describe_eating_habits()
        print(f"推荐的菜品是: {self.favorite_food}。")

    def check(self):
        if self.age >= 18:
            info = f"我叫{self.name}，身高{self.hight}，今年{self.age}，什么都可以看。"
        elif self.age >= 18:
            info = f"我叫{self.name}，身高{self.hight}，今年{self.age}，大多可以看。"
        else:
            info = f"我叫{self.name}，身高{self.hight}，今年{self.age}，什么都不能看。"
        print(info)
        
class DogClass(Animal):
    def __init__(self, name, age, favorite_food):
        super().__init__(name, age, favorite_food)


    def describe_eating_habits(self):
        info = f"喜欢的食物是: {self.favorite_food}。"
        super().describe_eating_habits()
        print(info)

qqm = HumanClass("秋秋咪", 18, "枣馒头", 179)
qqm.check()
qqm.describe_eating_habits()
mmm = HumanClass("喵喵喵", 11, "棒棒糖", 164.5)
mmm.check();
mmm.describe_eating_habits()
zeze = DogClass("啧啧", 3, "大骨头")
zeze.describe_eating_habits()