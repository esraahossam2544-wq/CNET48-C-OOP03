// See https://aka.ms/new-console-template for more information
#region part01
//q1 a
//Method Overloading:

//Creating more than one method with the same name in the same class, but with different parameters (in number or type)
//Resolved at compile time
//Has nothing to do with inheritance

//Method Overriding:

//Replacing the implementation of a method inherited from a parent class in a child class
//Requires the parent method to be virtual and the child to use override
//Same name, exact same parameters
//Resolved at runtime
//b
//static Binding(Early Binding):

//The compiler decides which method to call at compile time
//Happens with regular (non-virtual) methods, and all overloaded methods

//Dynamic Binding (Late Binding):

//The method to call is decided at runtime, based on the actual type of the object
//Only happens with virtual + override (this is the foundation of polymorphism)
//q2 
//A sealed class means no other class can inherit from it.
//
//b) Difference between a sealed class and a sealed method:

//A sealed class blocks inheritance from the entire class — no other class can inherit from it at all, 
//    meaning none of its members can be extended or overridden by any subclass, because there simply can't be a subclass.

//A sealed method only blocks overriding of that one specific method. The rest of the class can still be inherited from normally, 
//    and any other virtual methods in it remain free to be overridden — only that particular sealed method is locked from further overriding.
//c
//No, it cannot. 
//    That's exactly the purpose of the sealed keyword — it stops the override chain at that point. 
//    Once a method (which was already overridden once) is marked sealed, any class that inherits from that point onward is not allowed to override it again.
//    This is used when you want to guarantee that a specific piece of behavior stays fixed and unchangeable at every further level of inheritance,
//    no matter how many more subclasses get created later.
#endregion